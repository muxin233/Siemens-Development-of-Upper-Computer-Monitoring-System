using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using PLC_Monitor.Models;

namespace PLC_Monitor.Services
{
    /// <summary>
    /// 简化 ST（Structured Text）语法解析执行引擎
    /// 支持：赋值、IF/THEN/ELSE/END_IF、比较运算、逻辑运算、括号
    /// 变量名对应 MonitorItem.Name，通过 PlcService/S7和ModbusTCP 双服务读写
    /// </summary>
    public class STEngine
    {
        private readonly ICommService _plc;
        private readonly ICommService? _modbus;  // Modbus TCP 服务（可选）
        private readonly Dictionary<string, MonitorItem> _varMap;
        private readonly Dictionary<string, object> _cache = new();

        public STEngine(ICommService plc, IEnumerable<MonitorItem> monitorItems, ICommService? modbus = null)
        {
            _plc = plc;
            _modbus = modbus;
            _varMap = monitorItems?.ToDictionary(m => m.Name, m => m)
                      ?? new Dictionary<string, MonitorItem>();
        }

        /// <summary>执行 ST 脚本，返回成功与否及错误信息</summary>
        public (bool Success, string Error) Execute(string script)
        {
            try
            {
                _cache.Clear();
                var cleaned = StripComments(script);
                var statements = SplitStatements(cleaned);
                foreach (var stmt in statements)
                {
                    if (string.IsNullOrWhiteSpace(stmt)) continue;
                    Interpret(stmt);
                }
                return (true, "");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        // ================================================================
        //  注释清除
        // ================================================================
        private static string StripComments(string src)
        {
            var result = "";
            int i = 0;
            while (i < src.Length)
            {
                if (src[i] == '/' && i + 1 < src.Length && src[i + 1] == '/')
                {
                    while (i < src.Length && src[i] != '\n') i++;
                }
                else if (src[i] == '(' && i + 1 < src.Length && src[i + 1] == '*')
                {
                    i += 2;
                    while (i < src.Length - 1 && !(src[i] == '*' && src[i + 1] == ')'))
                        i++;
                    i += 2;
                }
                else
                {
                    result += src[i];
                    i++;
                }
            }
            return result;
        }

        // ================================================================
        //  语句拆分（按分号，但尊重 IF 块）
        // ================================================================
        private static List<string> SplitStatements(string src)
        {
            var result = new List<string>();
            var current = "";
            int ifDepth = 0;

            for (int i = 0; i < src.Length; i++)
            {
                // 简单的 IF/END_IF 深度跟踪（不处理嵌套字符串内的关键字）
                var remaining = src.Substring(i);
                if (ifDepth == 0)
                {
                    if (remaining.StartsWith("IF ", StringComparison.OrdinalIgnoreCase) ||
                        remaining.StartsWith("IF(", StringComparison.OrdinalIgnoreCase))
                        ifDepth++;
                    else if (remaining.StartsWith(";"))
                    {
                        current += ';';
                        result.Add(current.Trim());
                        current = "";
                        i++; // skip ';'
                        continue;
                    }
                }
                else
                {
                    if (remaining.StartsWith("IF ", StringComparison.OrdinalIgnoreCase) ||
                        remaining.StartsWith("IF(", StringComparison.OrdinalIgnoreCase))
                        ifDepth++;
                    else if (remaining.StartsWith("END_IF", StringComparison.OrdinalIgnoreCase))
                        ifDepth--;
                }
                current += src[i];
            }
            if (!string.IsNullOrWhiteSpace(current))
                result.Add(current.Trim());
            return result;
        }

        // ================================================================
        //  解释执行单条语句
        // ================================================================
        private void Interpret(string stmt)
        {
            stmt = stmt.Trim().TrimEnd(';').Trim();

            // IF 语句
            if (stmt.StartsWith("IF ", StringComparison.OrdinalIgnoreCase) ||
                stmt.StartsWith("IF(", StringComparison.OrdinalIgnoreCase))
            {
                ExecuteIf(stmt);
                return;
            }

            // 赋值语句
            var assignIdx = stmt.IndexOf(":=");
            if (assignIdx >= 0)
            {
                var varName = stmt[..assignIdx].Trim();
                var exprStr = stmt[(assignIdx + 2)..].Trim();
                var value = EvalExpression(exprStr);
                WriteVar(varName, value);
                return;
            }

            throw new Exception($"无法识别的语句: {stmt}");
        }

        // ================================================================
        //  IF 语句执行
        // ================================================================
        private void ExecuteIf(string stmt)
        {
            // 格式: IF Cond THEN Stmts [ELSE Stmts] END_IF
            var upper = stmt.ToUpperInvariant();
            var thenIdx = FindKeyword(stmt, "THEN");
            var elseIdx = FindKeyword(stmt, "ELSE");
            var endIdx = FindKeyword(stmt, "END_IF");

            if (thenIdx < 0 || endIdx < 0)
                throw new Exception("IF 语句格式错误，缺少 THEN 或 END_IF");

            var condStr = stmt[2..thenIdx].Trim();
            var condResult = EvalCondition(condStr);

            if (condResult)
            {
                var trueStart = thenIdx + 5;
                var trueEnd = elseIdx > thenIdx ? elseIdx : endIdx;
                var trueBlock = stmt[trueStart..trueEnd].Trim();
                foreach (var s in SplitBySemicolon(trueBlock))
                    if (!string.IsNullOrWhiteSpace(s)) Interpret(s.Trim());
            }
            else if (elseIdx > thenIdx)
            {
                var falseStart = elseIdx + 4;
                var falseEnd = endIdx;
                var falseBlock = stmt[falseStart..falseEnd].Trim();
                foreach (var s in SplitBySemicolon(falseBlock))
                    if (!string.IsNullOrWhiteSpace(s)) Interpret(s.Trim());
            }
        }

        private static int FindKeyword(string src, string kw)
        {
            var upper = src.ToUpperInvariant();
            var kwUpper = kw.ToUpperInvariant();
            for (int i = 0; i <= upper.Length - kwUpper.Length; i++)
            {
                if (upper.Substring(i, kwUpper.Length) == kwUpper)
                {
                    // 检查边界（前面是空格或开头，后面是空格或分号或结束）
                    var beforeOk = i == 0 || char.IsWhiteSpace(src[i - 1]) || src[i - 1] == ';';
                    var afterOk = i + kwUpper.Length >= src.Length || char.IsWhiteSpace(src[i + kwUpper.Length]) || src[i + kwUpper.Length] == ';';
                    if (beforeOk && afterOk) return i;
                }
            }
            return -1;
        }

        private static List<string> SplitBySemicolon(string src)
        {
            var result = new List<string>();
            var current = "";
            foreach (var c in src)
            {
                if (c == ';')
                {
                    result.Add(current.Trim());
                    current = "";
                }
                else current += c;
            }
            if (!string.IsNullOrWhiteSpace(current)) result.Add(current.Trim());
            return result;
        }

        // ================================================================
        //  条件求值（比较运算）
        // ================================================================
        private bool EvalCondition(string cond)
        {
            // 支持的运算符优先级：NOT > AND > OR，比较运算符
            // 简化：先按 OR 拆分，再按 AND 拆分，最后求值比较
            return EvalOr(cond.Trim());
        }

        private bool EvalOr(string cond)
        {
            var parts = SplitByKeyword(cond, "OR");
            if (parts.Length == 1) return EvalAnd(cond.Trim());
            return parts.Any(p => EvalAnd(p.Trim()));
        }

        private bool EvalAnd(string cond)
        {
            var parts = SplitByKeyword(cond, "AND");
            if (parts.Length == 1) return EvalNot(cond.Trim());
            return parts.All(p => EvalNot(p.Trim()));
        }

        private bool EvalNot(string cond)
        {
            cond = cond.Trim();
            if (cond.StartsWith("NOT ", StringComparison.OrdinalIgnoreCase))
                return !EvalCompare(cond[4..].Trim());
            return EvalCompare(cond);
        }

        private bool EvalCompare(string cond)
        {
            // 支持的二元比较：=, <>, <, >, <=, >=
            var ops = new[] { "<=", ">=", "<>", "=", "<", ">" };
            foreach (var op in ops)
            {
                var idx = FindOperator(cond, op);
                if (idx >= 0)
                {
                    var left = cond[..idx].Trim();
                    var right = cond[(idx + op.Length)..].Trim();
                    var lv = EvalExpression(left);
                    var rv = EvalExpression(right);
                    return Compare(lv, rv, op);
                }
            }
            // 无运算符：布尔值判断
            var v = EvalExpression(cond);
            return ToBool(v);
        }

        private static int FindOperator(string src, string op)
        {
            for (int i = 0; i <= src.Length - op.Length; i++)
            {
                if (src.Substring(i, op.Length) == op)
                {
                    // 确保不是变量名的一部分（前面不是字母数字，后面不是字母数字）
                    var beforeOk = i == 0 || !char.IsLetterOrDigit(src[i - 1]);
                    var afterOk = i + op.Length >= src.Length || !char.IsLetterOrDigit(src[i + op.Length]);
                    if (beforeOk && afterOk) return i;
                }
            }
            return -1;
        }

        // ================================================================
        //  表达式求值（支持 + - * / 和括号）
        // ================================================================
        private object EvalExpression(string expr)
        {
            expr = expr.Trim();
            if (string.IsNullOrEmpty(expr)) return 0;

            // 括号
            if (expr.StartsWith("(") && expr.EndsWith(")"))
            {
                var balance = 0;
                var isWrap = true;
                for (int i = 0; i < expr.Length; i++)
                {
                    if (expr[i] == '(') balance++;
                    if (expr[i] == ')') balance--;
                    if (balance == 0 && i < expr.Length - 1) { isWrap = false; break; }
                }
                if (isWrap) return EvalExpression(expr[1..^1].Trim());
            }

            // 加减
            var parts = SplitByAddSub(expr);
            if (parts.Length > 1)
            {
                double result = ToNumber(EvalTerm(parts[0].Trim()));
                for (int i = 1; i < parts.Length; i++)
                {
                    var p = parts[i].Trim();
                    if (p.StartsWith("+")) result += ToNumber(EvalTerm(p[1..].Trim()));
                    else result -= ToNumber(EvalTerm(p[1..].Trim()));
                }
                return result;
            }

            return EvalTerm(expr);
        }

        private object EvalTerm(string expr)
        {
            expr = expr.Trim();
            var parts = SplitByMulDiv(expr);
            if (parts.Length > 1)
            {
                double result = ToNumber(EvalFactor(parts[0].Trim()));
                for (int i = 1; i < parts.Length; i++)
                {
                    var p = parts[i].Trim();
                    if (p.StartsWith("*")) result *= ToNumber(EvalFactor(p[1..].Trim()));
                    else result /= ToNumber(EvalFactor(p[1..].Trim()));
                }
                return result;
            }
            return EvalFactor(expr);
        }

        private object EvalFactor(string expr)
        {
            expr = expr.Trim();

            // 括号
            if (expr.StartsWith("("))
                return EvalExpression(expr);

            // 负号
            if (expr.StartsWith("-"))
                return -(ToNumber(EvalFactor(expr[1..].Trim())));

            // TRUE / FALSE
            if (expr.Equals("TRUE", StringComparison.OrdinalIgnoreCase)) return 1;
            if (expr.Equals("FALSE", StringComparison.OrdinalIgnoreCase)) return 0;

            // 数字
            if (double.TryParse(expr, NumberStyles.Any, CultureInfo.InvariantCulture, out var num))
                return num;

            // 变量：先从缓存读，缓存没有从 PLC 读
            if (_cache.TryGetValue(expr, out var cached))
                return cached;

            var value = ReadVar(expr);
            _cache[expr] = value;
            return value;
        }

        // ================================================================
        //  工具方法
        // ================================================================
        private static string[] SplitByKeyword(string src, string kw)
        {
            var result = new List<int> { 0 };
            var upper = src.ToUpperInvariant();
            var kwUpper = kw.ToUpperInvariant();
            int depth = 0;
            for (int i = 0; i <= upper.Length - kwUpper.Length; i++)
            {
                if (src[i] == '(') depth++;
                if (src[i] == ')') depth--;
                if (depth == 0)
                {
                    if (upper.Substring(i, kwUpper.Length) == kwUpper)
                    {
                        var beforeOk = i == 0 || !char.IsLetterOrDigit(src[i - 1]);
                        var afterOk = i + kwUpper.Length >= src.Length || !char.IsLetterOrDigit(src[i + kwUpper.Length]);
                        if (beforeOk && afterOk)
                        {
                            result.Add(i);
                            i += kwUpper.Length;
                        }
                    }
                }
            }
            result.Add(src.Length);
            var parts = new List<string>();
            for (int i = 0; i < result.Count - 1; i++)
                parts.Add(src[result[i]..result[i + 1]]);
            return parts.ToArray();
        }

        private static string[] SplitByAddSub(string src)
        {
            // 从右到左找顶层 + -
            var result = new List<int> { 0 };
            int depth = 0;
            for (int i = 0; i < src.Length; i++)
            {
                if (src[i] == '(') depth++;
                if (src[i] == ')') depth--;
                if (depth == 0 && (src[i] == '+' || src[i] == '-'))
                {
                    // 确保 - 不是负号（前面不是数字或变量结尾）
                    if (src[i] == '-' && i > 0 && (char.IsLetterOrDigit(src[i - 1]) || src[i - 1] == ')'))
                    {
                        result.Add(i);
                    }
                    else if (src[i] == '+')
                    {
                        result.Add(i);
                    }
                }
            }
            if (result.Count == 1) return new[] { src };
            result.Add(src.Length);
            var parts = new List<string>();
            for (int i = 0; i < result.Count - 1; i++)
                parts.Add(src[result[i]..result[i + 1]]);
            return parts.ToArray();
        }

        private static string[] SplitByMulDiv(string src)
        {
            var result = new List<int> { 0 };
            int depth = 0;
            for (int i = 0; i < src.Length; i++)
            {
                if (src[i] == '(') depth++;
                if (src[i] == ')') depth--;
                if (depth == 0 && (src[i] == '*' || src[i] == '/'))
                {
                    result.Add(i);
                }
            }
            if (result.Count == 1) return new[] { src };
            result.Add(src.Length);
            var parts = new List<string>();
            for (int i = 0; i < result.Count - 1; i++)
                parts.Add(src[result[i]..result[i + 1]]);
            return parts.ToArray();
        }

        private static double ToNumber(object obj) =>
            obj is double d ? d : (obj is int i ? i : Convert.ToDouble(obj));

        private static bool ToBool(object obj)
        {
            if (obj is double d) return Math.Abs(d) > 1e-9;
            if (obj is int i) return i != 0;
            if (obj is bool b) return b;
            return Convert.ToDouble(obj) != 0;
        }

        private static bool Compare(object lv, object rv, string op)
        {
            var l = ToNumber(lv);
            var r = ToNumber(rv);
            return op switch
            {
                "=" => Math.Abs(l - r) < 1e-9,
                "<>" => Math.Abs(l - r) >= 1e-9,
                "<" => l < r,
                ">" => l > r,
                "<=" => l <= r,
                ">=" => l >= r,
                _ => false
            };
        }

        // ================================================================
        //  PLC 变量读写（自动识别 TCP: 前缀路由到 ModbusTCP）
        // ================================================================
        private ICommService GetService(string addr)
        {
            if (addr.StartsWith("TCP:") && _modbus != null && _modbus.IsConnected)
                return _modbus;
            if (_plc.IsConnected)
                return _plc;
            throw new Exception("无可用连接（S7和ModbusTCP均未连接）");
        }

        private object ReadVar(string name)
        {
            if (!_varMap.TryGetValue(name, out var item))
                throw new Exception($"变量 [{name}] 未定义（请在主页监控列表中添加该名称的变量）");

            var addr = item.Addr.StartsWith("TCP:") ? item.Addr[4..] : item.Addr;
            var svc = GetService(item.Addr);
            var val = svc.ReadValue(addr, item.Type);
            return val switch
            {
                double d => d,
                int i => (double)i,
                bool b => b ? 1.0 : 0.0,
                _ => Convert.ToDouble(val)
            };
        }

        private void WriteVar(string name, object value)
        {
            if (!_varMap.TryGetValue(name, out var item))
                throw new Exception($"变量 [{name}] 未定义（请在主页监控列表中添加该名称的变量）");

            var type = item.Type.ToLower();
            string strVal;
            if (type.Contains("bool"))
            {
                strVal = ToBool(value) ? "true" : "false";
            }
            else if (type.Contains("int16") || type.Contains("byte"))
            {
                strVal = Math.Round(ToNumber(value)).ToString();
            }
            else
            {
                strVal = ToNumber(value).ToString(CultureInfo.InvariantCulture);
            }
            var addr = item.Addr.StartsWith("TCP:") ? item.Addr[4..] : item.Addr;
            var svc = GetService(item.Addr);
            svc.WriteValue(addr, item.Type, strVal);
        }
    }
}
