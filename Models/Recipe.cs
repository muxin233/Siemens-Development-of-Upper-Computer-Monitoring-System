namespace PLC_Monitor.Models;

/// <summary>
/// 配方
/// </summary>
public class Recipe
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public string CreatedBy { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? UpdatedAt { get; set; }
}

/// <summary>
/// 配方参数项（一个配方包含多个参数）
/// </summary>
public class RecipeItem
{
    public int Id { get; set; }
    public int RecipeId { get; set; }
    public string ParameterName { get; set; } = "";
    public string Address { get; set; } = "";
    public string DataType { get; set; } = "Int16"; // Int16, Float, Bool, Byte
    public string DefaultValue { get; set; } = "0";
    public string Unit { get; set; } = "";
    public string Description { get; set; } = "";
    public int SortOrder { get; set; }
}
