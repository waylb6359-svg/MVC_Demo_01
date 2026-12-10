using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Net.NetworkInformation;
using System.Reflection.Metadata;
using System.Runtime.Intrinsics.X86;
using System.Xml.Linq;
using static System.Net.WebRequestMethods;

namespace MVC_Demo_01
{
    public class Program
    {
        public static void Main(string[] args)
        {
            //1.الـ MVC
            
            //هي طريقة لتنظيم الكود بنقسم فيها المشروع 3 أجزاء، بدل ما نكتب كل حاجة في مكان واحد ونتوه.
            
            //الـ Model فيه الداتا والقواعد بتاعتها، والـ View هي الصفحة اللي بتتعرض لليوزر وبنكتب فيها HTML ومعاه C#، والـ Controller هو اللي بيربط بينهم: بيستقبل الـ request ويجيب الداتا ويختار الـ View المناسبة.
            
            //فايدة التقسيمة إن كل جزء ليه شغلته، فالكود بيبقى أسهل في القراية والتعديل والـ testing.
            
            //وفيه conventions لازم نمشي عليها.اسم الـ Controller بينتهي بكلمة Controller، والـ Views بتاعته بتتحط في فولدر بنفس اسمه، واسم ملف الـ View على اسم الـ Action. ولو الـ View مش موجودة في الفولدر ده بيدوّر عليها في Shared.
            
            //2.الـ Actions
            
            //الـ Action هي public method جوه الـ Controller بترد على الـ request.ماينفعش تكون static أو generic، ولو عندي method public ومش عايز حد يوصلها من الـ URL بحط فوقها[NonAction].
            
            //وكل Action بترجع result، ممكن تكون صفحة أو JSON أو نص أو ملف أو redirect أو status code.لو هي دايماً بترجع نفس النوع ممكن أحدده، ولو النوع بيتغير حسب شرط بستخدم IActionResult.
            
            //3. الـ Middleware
            
            //الـ request مش بيوصل للـ Controller على طول، بيعدي الأول على pipeline فيها كذا middleware بالترتيب، والـ response بيرجع عليهم بالعكس.
            
            //كل middleware ممكن يعمل شغل قبل اللي بعده وبعده، أو يوقف الطلب ويرد على طول. Use تقدر تنادي اللي بعدها، و Run بتنهي الـ pipeline، و Map بتعمل فرع لـ path معين.
            
            //والترتيب بيفرق جداً: الـ Exception Handler بيبقى في الأول عشان يمسك أي error بعده، والـ Static Files بدري عشان الملفات ترجع من غير ما تدخل على الـ MVC، والـ Authorization بعد الـ Routing عشان يعرف الطلب رايح فين.
            
            //4. الـ Routing
            
            //ده اللي بيربط الـ URL بالـ Controller والـ Action.الـ route الافتراضي فيه controller و action و id، ولو الأول أو التاني مش مكتوبين بياخدوا قيمة default، أما الـ id فاختياري.
            
            //وفيه طريقتين: Conventional Routing وبنعرّفه في Program.cs، وبنكتب الـ route المحدد قبل العام لأنهم بيتفحصوا بالترتيب.و Attribute Routing وبنكتبه فوق الـ Controller أو الـ Action نفسها.
            
            //وممكن نحط constraints على الـ parameters عشان تقبل نوع أو طول معين، ولو الشرط ماتحققش الـ route مش بيتطابق.
            
            //5. الـ Model Binding
            
            //بيملا الـ parameters من الـ request لوحده على حسب الاسم، وبيدوّر في الأنواع البسيطة في الـ Form ثم الـ Route ثم الـ Query String. ولو عايز أحدد المصدر بنفسي بستخدم attributes زي [FromQuery] أو[FromBody].
            
            //ولو الـ parameter عبارة عن object، بيعمله ويملا الـ properties بتاعته.ولو التحويل فشل، القيمة بتفضل بالـ default والغلط بيتسجل في ModelState.
            
            //6. الـ Validation
            
            //بنحط قواعد على الـ properties في الـ Model، وقبل ما نحفظ أي حاجة بنتأكد من ModelState.IsValid.لو فيه غلط بنرجع نفس الصفحة برسايل الأخطاء، عشان الداتا الغلط ماتتخزنش.
            
            ///////////////////////////////////////////////////////////////////////////////////
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
