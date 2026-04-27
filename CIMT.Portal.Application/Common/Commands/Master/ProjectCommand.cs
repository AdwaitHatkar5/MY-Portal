public class ProjectCommand
{
    public string? Pname { get; set; }
    public string? ClientName { get; set; }
    public string? PlanType { get; set; }
    public string? PlanTypeValue { get; set; }
    public string? GoDiff { get; set; }
    public string? Range { get; set; }
    public int? BM_ID { get; set; }
    public string? DO_Number { get; set; }
    public string? ProjectType { get; set; }
    //public DateTime? EndDate { get; set; }

    public bool? IsActive { get; set; }
    public bool? IsDisabled { get; set; }
    public string? ActiveStatus { get; set; }

    public int? ID { get; set; }

    public int roleId { get; set; }

    public int loginId { get; set; }
    public string? creativedate { get; set; }
    public string? DO_Receivedate { get; set; }
    public double? Days { get; set; }
    public int? Extention { get; set; }
    public string? Quarter { get; set; }
}
public class ProjectGetCommand
{
    public int roleId { get; set; }

    public int loginId { get; set; }

}