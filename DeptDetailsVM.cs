public class DeptDetailsVM
{
    public string DeptName { get; set; }
    public string DeptState { get; set; } // Main or Branch
    public List<string> SeniorStudents { get; set; } // الطلبة اللي > 25 سنة
}
