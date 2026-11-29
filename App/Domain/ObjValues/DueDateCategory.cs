using System.ComponentModel.DataAnnotations;

namespace App.Domain.ObjValues {
    public enum DueDateCategory : short {
        [Display(Name = "未指定")]
        Unspecified = 0,

        [Display(Name = "労務評価")]
        LaborEvaluation = 1
    }
}
