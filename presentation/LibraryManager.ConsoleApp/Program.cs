using LibraryManager.Persistance.Data;
using System.Net;
using System.Reflection;
using static System.Reflection.Metadata.BlobBuilder;

namespace LibraryManager.ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            AppDbContext context = new AppDbContext();
            ManagmentApplication app = new ManagmentApplication(context);
            app.run();
        }
    }
}



//MiniProject(Entity - Framework)
//EntityFramework tetbiq ederek Online-Library application yaradirsiz:

//Book class:

//Id,
//Name,
//PageCount,
//AuthorId,
//Author Author,
//List<ReservedItem> ReservedItems
//------


//Author class:

//Id,
//Name,
//Surname?,
//Gender Gender,
//List<Book> Books
//-----
//ReservedItem class:

//Id,
//FinCode,
//StartDate,
//EndDate,
//BookId,
//Book Book,
//Status Status
//-----
//Gender enum:

//Female,
//Male,
//Other,
//Unknown
//----
//Status enum:

//Confirmed, -Kitab reserv olunub goturulmeyib
//Started, -Kitab istifadeci terefinden goturulub
//Completed, -Kitab qaytarilib
//Canceled -Reservation legv olunub
//-----------------------------------------

//Application ishe dushdukde ashagidaki menu cixmalidir:

//1. Create Book
//2. Delete Book
//3. Get Book by Id
//4. Show All Books
//5. Create Author
//6. Show All Authors
//7. Show Author's Books
//8. Reserve Book
//9. Reservation List
//10.Change Reservation Status
//11.User's Reservations List


//1.Create Book - Kitab yaratmaq uchun lazim olan butun melumatlar istifadeciden toplanir ve Book yaradilaraq melumat bazasina gonderilir. Mutleq AuthorId gonderildikde bu Id-li Author-un movcud olub olmadigi yoxlanmalidir.

//2.Delete Book - Id qebul edir bu Id-li Book tapilaraq melumat bazasindan silinir(optional: eger Book hal-hazirda istifadededirse silinmesin)

//3.Get Book By Id - Id gonderilir hemin Id-li kitabin Melumatlari cixarilir(optional:Bu kitabin reservation tarixcesini gosterirsiz)

//4.Show All Books - Butun Kitablarin melumatini Ekrana chap edir(Id, Name, PageCount ve Authorun Adi)

//5.Create Author - Auhtor yaratmaq uchun lazim olan butun melumatlar istifadeciden toplanir ve Author yaradilaraq melumat bazasina gonderilir. Author yaradarken Surname gonderilmesede olar bezi yazicilar legeblerden istifade ede bilir .

//6.Show All Authors - Butun Author-larin melumatlarin ekrana print edir(Id, Name, Kitablarinin sayi)

//7.Show Author's Books - Id gonderilir hemin Id-li authorun butun kitablarinin umumi melumati ekrana cap edilir

//8.Reserve Book - Id gonderilir Hemin Id-li kitab tapilir ve istifadeciden kitabi hansi araliqlarda icareye gotureceyini qeyd etmelidir.
//ilk olaraq bashlangic tarixini sonra ise bitish tarixni qeyd etmelidir. Kitabin kim terefinden goturulduyunu bilmeyimiz uchun FinCode gotururuk.
//Tarixleri mutleq yoxlamaliyiq. (optional: bir FinCode sahibi eyni anda maksimum 3 kitabi icareye goture bilmelidir)

//9.Reservation List - Butun ReservationItem-lari statusuna gore siralayib ekrana cap edir

//10.Change Reservation Status - Id gonderilir hemin Id-li reservationun Statusunu secilen Status-a deyishdiririk

//11.User's Reservations List - FinCode gonderilir hemin FinCode-lu butun ReservedItems-lari ekrana cap edir
