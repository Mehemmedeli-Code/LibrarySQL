using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManager.Domain.Enums
{
    public enum Status
    {
        Confirmed,   // Kitab rezerv olunub
        Started,     // Kitab istifadəçi tərəfindən götürülüb
        Completed,   // Kitab qaytarılıb
        Canceled     // Reservation ləğv olunub
    }
}
