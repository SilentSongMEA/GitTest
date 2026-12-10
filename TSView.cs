

using Microsoft.AspNetCore.Http;
using Microsoft.ML.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace HamiranTS.Models.ViewModels
{



    // Price ==============================================================================


    public class BooksCreateEditViewModel
    {
        public BooksCreateEditViewModel(BooksSubCategoriesViewModel _SubCategoriesVM)
        {
            SubCategoriesVM = _SubCategoriesVM;
        }

        public BooksCreateEditViewModel()
        {

        }
        public int CityID { get; set; }
        public int ProvinceID { get; set; }
        public string Title { get; set; }
        //public short Weight { get; set; }
        public string Language_Name { get; set; }
        public string User_Name_Edit { get; set; }
        public string User_Full_Name_Edit { get; set; }
        public string User_Name_Create { get; set; }
        public string User_Full_Name_Create { get; set; }
        public int Kala_id { get; set; }
        public string base_Price { get; set; }
        public string base_Size { get; set; }
        public string Kala_Name { get; set; }
        public DateTime? EditDate { get; set; }

        public int BookID { get; set; }
        [Display(Name = "تاریخ اعلام قیمت ")]
        public DateTime? PublishDate { get; set; }

        public BooksSubCategoriesViewModel SubCategoriesVM { get; set; }

        public IEnumerable<TreeViewCategory> Categories { get; set; }

        //[Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        [Display(Name = "عنوان ")]
        [DefaultValue("0")]
        //public string Title { get; set; }

        public bool RecentIsPublish { get; set; }

        [Display(Name = "خلاصه")]
        public string Summary { get; set; }

        //[Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        [Display(Name = "قیمت")]
        public int Price { get; set; }

        //[Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        [Display(Name = "موجودی")]
        public int Stock { get; set; }
        public string File { get; set; }

        [Display(Name = "تعداد صفحات")]
        [DefaultValue("0")]
        public int NumOfPages { get; set; }

        [Display(Name = "وزن")]
        [DefaultValue("0")]
        public short Weight { get; set; }

        [Display(Name = "شابک")]
        public string ISBN { get; set; }



        [Display(Name = " مشخصات متقاضی مورد تایید است.")]
        public bool IsPublish { get; set; }


        [Display(Name = "سال انتشار")]
        [DefaultValue("0")]
        public int PublishYear { get; set; }

        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        [Display(Name = "نام کالا")]
        //[DefaultValue("1")]
        public int LanguageID { get; set; }

        //[Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        [Display(Name = "ناشر")]
        // [DefaultValue("1")]
        public int PublisherID { get; set; }

        //[Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        [Display(Name = "نویسندگان")]
        [DefaultValue("1")]
        public int[] AuthorID { get; set; }

        [Display(Name = "مترجمان")]
        [DefaultValue("1")]
        public int[] TranslatorID { get; set; }

        public int[] CategoryID { get; set; }


        public string User_Id_Fk_Create { get; set; }
        //[Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        //[MinLength(10, ErrorMessage="کد ملی یک عدد 10 رقمی!")]
        //[MaxLength(10, ErrorMessage = "کد ملی یک عدد 10 رقمی!")]
        //[RegularExpression(@"[1-9]", ErrorMessage = "کد ملی فقط شامل عدد!")]
        [Display(Name = "کد ملی")]
        public string Pr_National_code { get; set; }
        public string Pr_Save_Date { get; set; }
        public string Pr_Introducing { get; set; }
        public string Pr_Part { get; set; }
        // [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        [Display(Name = "نام")]
        public string Pr_Name { get; set; }
        // [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        [Display(Name = "نام خانوادگی")]
        public string Pr_LastName { get; set; }
        public string Pr_FatherName { get; set; }
        public string Pr_Religion { get; set; }
        public string Pr_Birth_Place { get; set; }
        public string Pr_Birth_Year { get; set; }
        public string Pr_Certificate_No { get; set; }
        public string Pr_Religion2 { get; set; }
        public string Pr_Education_Level { get; set; }
        public string Pr_Corrected { get; set; }
        public string Pr_Education_Locate { get; set; }
        public string Pr_Privious_Job { get; set; }
        public string Pr_Privious_Job_Address { get; set; }
        public string Pr_privious_Job_Tel { get; set; }
        public string Pr_Privious_Job_Manager { get; set; }
        public string Pr_Privious_Job_Date { get; set; }
        public string Pr_Privious_Job_Seperate_Reason { get; set; }
        public string Pr_Work_Job_Exprience { get; set; }
        public string Pr_Privious_Job_Salary { get; set; }
        public string Pr_Request_Salary { get; set; }
        public string Pr_Marital_Status { get; set; }
        public string Pr_Family_Count { get; set; }
        public string Pr_Child_Count { get; set; }
        public string Pr_Girl_Count { get; set; }
        public string Pr_Boy_Count { get; set; }
        public string Pr_Wife_Job { get; set; }
        public string Pr_Father_Job { get; set; }
        public string Pr_Mother_Job { get; set; }
        public string Pr_Qusetion_Home { get; set; }
        public string Pr_Qusetion_Car { get; set; }
        public string Pr_Qusetion_Cart { get; set; }
        public string Pr_Qusetion_Warranty { get; set; }
        public string Pr_Qusetion_Garantor { get; set; }
        public string Pr_Garantor_Address { get; set; }
        public string Pr_Qusetion_Finacial { get; set; }
        public string Pr_Question_SSO { get; set; }
        public string Pr_Question_ICT { get; set; }
        public string Pr_Question_English { get; set; }
        public string Pr_Question_Iron { get; set; }
        public string Pr_Question_Iron_Family { get; set; }
        public string Pr_Question_Tobacco { get; set; }
        public string Pr_Question_Bad_Background { get; set; }
        public string Pr_Home_Address { get; set; }
        public string Pr_Home_Tel { get; set; }
        public string Pr_Mobile { get; set; }
        public string Pr_Job_Desc { get; set; }
        public string Pr_Skill_Desc { get; set; }
        public string Pr_Extra_Desc { get; set; }
        public string Pr_Signature { get; set; }
        public string Pr_Master_Desc { get; set; }
        public string Pr_Master_IQ_Test { get; set; }
        public string Pr_Master_Character_Test { get; set; }
        public string Pr_Master_Addiction_Test { get; set; }
        public string Pr_Police_Clearance { get; set; }

        public float Pr_S1_Value { get; set; }
        public float Pr_S2_Value { get; set; }
        public float Pr_S3_Value { get; set; }
        public float Pr_S4_Value { get; set; }
        [Display(Name = "تست DISC")]
        public int Pr_Test_Down { get; set; }
        public int? Pr_In_Out_Status { get; set; }

        public float Pr_X1 { get; set; }
        public float Pr_X2 { get; set; }
        public float Pr_X3 { get; set; }
        public float Pr_X4 { get; set; }

        public string Pr_Sister { get; set; }
        public string Pr_Brother { get; set; }
        public string Pr_Connect_Type { get; set; }
        public string Pr_Connector_Name { get; set; }
        public string Pr_Iron_Name { get; set; }
        public string Pr_Last_Education { get; set; }
        public string Pr_Year_Education { get; set; }
        public string Pr_Field_Education { get; set; }
        public string Pr_Average_Education { get; set; }
        public string Pr_Univercity { get; set; }
        public string Pr_Soldier_Place { get; set; }
        public string Pr_Soldier_Exempt { get; set; }
        public string Pr_Soldier_Exempt_Type { get; set; }
        public string Pr_Alcoholic { get; set; }
        public string Pr_Why_Load_Background { get; set; }
        public string Pr_Force_Tel { get; set; }
        public string Pr_Car_Type { get; set; }
        public string Pr_Work_With_SSO { get; set; }
        public string Pr_Work_No_SSO { get; set; }
        public string Pr_Have_Job { get; set; }
        public string Pr_Td_Company1 { get; set; }
        public string Pr_Td_Company2 { get; set; }
        public string Pr_Td_Company3 { get; set; }
        public string Pr_Td_Company4 { get; set; }
        public string Pr_Td_Company5 { get; set; }
        public string Pr_Td_From_Year1 { get; set; }
        public string Pr_Td_From_Year2 { get; set; }
        public string Pr_Td_From_Year3 { get; set; }
        public string Pr_Td_From_Year4 { get; set; }
        public string Pr_Td_From_Year5 { get; set; }
        public string Pr_Td_To_Year1 { get; set; }
        public string Pr_Td_To_Year2 { get; set; }
        public string Pr_Td_To_Year3 { get; set; }
        public string Pr_Td_To_Year4 { get; set; }
        public string Pr_Td_To_Year5 { get; set; }
        public string Pr_Td_Position1 { get; set; }
        public string Pr_Td_Position2 { get; set; }
        public string Pr_Td_Position3 { get; set; }
        public string Pr_Td_Position4 { get; set; }
        public string Pr_Td_Position5 { get; set; }
        public string Pr_Td_Reason1 { get; set; }
        public string Pr_Td_Reason2 { get; set; }
        public string Pr_Td_Reason3 { get; set; }
        public string Pr_Td_Reason4 { get; set; }
        public string Pr_Td_Reason5 { get; set; }
        public string Pr_Td_Tel1 { get; set; }
        public string Pr_Td_Tel2 { get; set; }
        public string Pr_Td_Tel3 { get; set; }
        public string Pr_Td_Tel4 { get; set; }
        public string Pr_Td_Tel5 { get; set; }
        public string Pr_Td_Manager1 { get; set; }
        public string Pr_Td_Manager2 { get; set; }
        public string Pr_Td_Manager3 { get; set; }
        public string Pr_Td_Manager4 { get; set; }
        public string Pr_Td_Manager5 { get; set; }
        public string Pr_Td_Salary1 { get; set; }
        public string Pr_Td_Salary2 { get; set; }
        public string Pr_Td_Salary3 { get; set; }
        public string Pr_Td_Salary4 { get; set; }
        public string Pr_Td_Salary5 { get; set; }
        public string Pr_Test_Time { get; set; }
        public string Pr_All_Confimation { get; set; }

        public string Round_Number { get; set; }
        public string cash_load_branch { get; set; }
        public string cash_load_cutting { get; set; }
        public string cash_load_official { get; set; }
        public string cash_load_unofficial { get; set; }
        public string cash_load_5day_branch { get; set; }
        public string cash_load_5day_cutting { get; set; }
        public string cash_load_15day_branch { get; set; }
        public string cash_load_15day_cutting { get; set; }
        public string cash_5_15_official { get; set; }
        public string cash_5_15_unofficial { get; set; }
        public string cash_20_30_official { get; set; }
        public string cash_20_30_unofficial { get; set; }
        public string custom_35_45_branch { get; set; }
        public string custom_35_45_cutting { get; set; }
        public string custom_2month_branch { get; set; }
        public string custom_2month_cutting { get; set; }
        public string custom_2month_official { get; set; }
        public string custom_2month_unofficial { get; set; }
        public string custom_3month_branch { get; set; }
        public string custom_3month_cutting { get; set; }
        public string custom_3month_official { get; set; }
        public string custom_3month_unofficial { get; set; }
        public string custom_4month_official { get; set; }
        public string custom_4month_unofficial { get; set; }
        public string custom_5day_2month_branch { get; set; }
        public string custom_5day_2month_cutting { get; set; }

        public string F_cash_load_branch { get; set; }
        public string F_cash_load_cutting { get; set; }
        public string F_cash_load_official { get; set; }
        public string F_cash_load_unofficial { get; set; }
        public string F_cash_load_5day_branch { get; set; }
        public string F_cash_load_5day_cutting { get; set; }
        public string F_cash_load_15day_branch { get; set; }
        public string F_cash_load_15day_cutting { get; set; }
        public string F_cash_5_15_official { get; set; }
        public string F_cash_5_15_unofficial { get; set; }
        public string F_cash_20_30_official { get; set; }
        public string F_cash_20_30_unofficial { get; set; }
        public string F_custom_35_45_branch { get; set; }
        public string F_custom_35_45_cutting { get; set; }
        public string F_custom_2month_branch { get; set; }
        public string F_custom_2month_cutting { get; set; }
        public string F_custom_2month_official { get; set; }
        public string F_custom_2month_unofficial { get; set; }
        public string F_custom_3month_branch { get; set; }
        public string F_custom_3month_cutting { get; set; }
        public string F_custom_3month_official { get; set; }
        public string F_custom_3month_unofficial { get; set; }
        public string F_custom_4month_official { get; set; }
        public string F_custom_4month_unofficial { get; set; }
        public string F_custom_5day_2month_branch { get; set; }
        public string F_custom_5day_2month_cutting { get; set; }

        public bool Show_cash_load_branch { get; set; }
        public bool Show_cash_load_cutting { get; set; }
        public bool Show_cash_load_official { get; set; }
        public bool Show_cash_load_unofficial { get; set; }

        public bool Show_cash_load_5day_branch { get; set; }
        public bool Show_cash_load_5day_cutting { get; set; }

        public bool Show_cash_load_15day_branch { get; set; }
        public bool Show_cash_load_15day_cutting { get; set; }
        public bool Show_cash_5_15_official { get; set; }
        public bool Show_cash_5_15_unofficial { get; set; }
        public bool Show_cash_20_30_official { get; set; }
        public bool Show_cash_20_30_unofficial { get; set; }
        public bool Show_custom_35_45_branch { get; set; }
        public bool Show_custom_35_45_cutting { get; set; }
        public bool Show_custom_2month_branch { get; set; }
        public bool Show_custom_2month_cutting { get; set; }
        public bool Show_custom_2month_official { get; set; }
        public bool Show_custom_2month_unofficial { get; set; }
        public bool Show_custom_3month_branch { get; set; }
        public bool Show_custom_3month_cutting { get; set; }
        public bool Show_custom_3month_official { get; set; }
        public bool Show_custom_3month_unofficial { get; set; }
        public bool Show_custom_4month_official { get; set; }
        public bool? Show_custom_4month_unofficial { get; set; }
        public bool Show_custom_5day_2month_branch { get; set; }
        public bool Show_custom_5day_2month_cutting { get; set; }
        public string cash_5_15_branch { get; set; }
        public string cash_5_15_cutting { get; set; }
        public string custom_5_30_branch { get; set; }
        public string custom_5_30_cutting { get; set; }
        public bool Show_cash_5_15_branch { get; set; }
        public bool Show_cash_5_15_cutting { get; set; }
        public bool Show_custom_5_30_branch { get; set; }
        public bool Show_custom_5_30_cutting { get; set; }

        public string custom_35_2month_branch { get; set; }
        public string custom_35_2month_cutting { get; set; }
        public string custom_1month_branch { get; set; }
        public string custom_1month_cutting { get; set; }
        public bool Show_custom_35_2month_branch { get; set; }
        public bool Show_custom_35_2month_cutting { get; set; }
        public bool Show_custom_1month_branch { get; set; }
        public bool Show_custom_1month_cutting { get; set; }

        public int inside_outside { get; set; }
        public int Edu_status { get; set; }

        public string Custom_5_branch { get; set; }
        public string Custom_5_cutting { get; set; }

        public bool Show_custom_5_branch { get; set; }
        public bool Show_custom_5_cutting { get; set; }

        public string custom_35_45_official { get; set; }
        public string custom_35_45_unofficial { get; set; }
        public bool Show_custom_35_45_official { get; set; }
        public bool Show_custom_35_45_unofficial { get; set; }

        public bool Show_Custom_Fix_5_Official { get; set; }
        public bool Show_Custom_Fix_5_UnOfficial { get; set; }
        public bool Show_Custom_Fix_10_Official { get; set; }
        public bool Show_Custom_Fix_10_UnOfficial { get; set; }
        public bool Show_Custom_Fix_15_Official { get; set; }
        public bool Show_Custom_Fix_15_UnOfficial { get; set; }
        public bool Show_Custom_Fix_20_Official { get; set; }
        public bool Show_Custom_Fix_20_UnOfficial { get; set; }
        public bool Show_Custom_Fix_25_Official { get; set; }
        public bool Show_Custom_Fix_25_UnOfficial { get; set; }
        public bool Show_Custom_Fix_30_Official { get; set; }
        public bool Show_Custom_Fix_30_UnOfficial { get; set; }
        public bool Show_Custom_Fix_35_Official { get; set; }
        public bool Show_Custom_Fix_35_UnOfficial { get; set; }
        public bool Show_Custom_Fix_40_Official { get; set; }
        public bool Show_Custom_Fix_40_UnOfficial { get; set; }
        public bool Show_Custom_Fix_45_Official { get; set; }
        public bool Show_Custom_Fix_45_UnOfficial { get; set; }
        public bool Show_Custom_Fix_75_Official { get; set; }
        public bool Show_Custom_Fix_75_UnOfficial { get; set; }



        public bool Show_Custom_2_branch { get; set; }
        public bool Show_Custom_2_cutting { get; set; }
        public bool Show_Custom_3_branch { get; set; }
        public bool Show_Custom_3_cutting { get; set; }
        public bool Show_Custom_4_branch { get; set; }
        public bool Show_Custom_4_cutting { get; set; }
        public bool Show_Custom_50_branch { get; set; }
        public bool Show_Custom_50_cutting { get; set; }
        public bool Show_Custom_55_branch { get; set; }
        public bool Show_Custom_55_cutting { get; set; }
        public bool Show_Custom_65_branch { get; set; }
        public bool Show_Custom_65_cutting { get; set; }
        public bool Show_Custom_70_branch { get; set; }
        public bool Show_Custom_70_cutting { get; set; }
        public bool Show_Custom_80_branch { get; set; }
        public bool Show_Custom_80_cutting { get; set; }
        public bool Show_Custom_85_branch { get; set; }
        public bool Show_Custom_85_cutting { get; set; }
        public bool Show_Custom_95_branch { get; set; }
        public bool Show_Custom_95_cutting { get; set; }
        public bool Show_Custom_100_branch { get; set; }
        public bool Show_Custom_100_cutting { get; set; }
        public bool Show_Custom_105_branch { get; set; }
        public bool Show_Custom_105_cutting { get; set; }

        public bool Show_Custom_10_branch { get; set; }
        public bool Show_Custom_10_cutting { get; set; }
        public bool Show_Custom_15_branch { get; set; }
        public bool Show_Custom_15_cutting { get; set; }
        public bool Show_Custom_20_branch { get; set; }
        public bool Show_Custom_20_cutting { get; set; }
        public bool Show_Custom_25_branch { get; set; }
        public bool Show_Custom_25_cutting { get; set; }
        public bool Show_Custom_75_branch { get; set; }
        public bool Show_Custom_75_cutting { get; set; }

        public bool Show_Custom_5_Official { get; set; }
        public bool Show_Custom_5_UnOfficial { get; set; }



        public string Custom_Fix_5_Official { get; set; }
        public string Custom_Fix_5_UnOfficial { get; set; }
        public string Custom_Fix_10_Official { get; set; }
        public string Custom_Fix_10_UnOfficial { get; set; }
        public string Custom_Fix_15_Official { get; set; }
        public string Custom_Fix_15_UnOfficial { get; set; }
        public string Custom_Fix_20_Official { get; set; }
        public string Custom_Fix_20_UnOfficial { get; set; }
        public string Custom_Fix_25_Official { get; set; }
        public string Custom_Fix_25_UnOfficial { get; set; }
        public string Custom_Fix_30_Official { get; set; }
        public string Custom_Fix_30_UnOfficial { get; set; }
        public string Custom_Fix_35_Official { get; set; }
        public string Custom_Fix_35_UnOfficial { get; set; }
        public string Custom_Fix_40_Official { get; set; }
        public string Custom_Fix_40_UnOfficial { get; set; }
        public string Custom_Fix_45_Official { get; set; }
        public string Custom_Fix_45_UnOfficial { get; set; }
        public string Custom_Fix_75_Official { get; set; }
        public string Custom_Fix_75_UnOfficial { get; set; }


        public string Custom_2_branch { get; set; }
        public string Custom_2_cutting { get; set; }
        public string Custom_3_branch { get; set; }
        public string Custom_3_cutting { get; set; }
        public string Custom_4_branch { get; set; }
        public string Custom_4_cutting { get; set; }
        public string Custom_50_branch { get; set; }
        public string Custom_50_cutting { get; set; }
        public string Custom_55_branch { get; set; }
        public string Custom_55_cutting { get; set; }
        public string Custom_65_branch { get; set; }
        public string Custom_65_cutting { get; set; }
        public string Custom_70_branch { get; set; }
        public string Custom_70_cutting { get; set; }
        public string Custom_80_branch { get; set; }
        public string Custom_80_cutting { get; set; }
        public string Custom_85_branch { get; set; }
        public string Custom_85_cutting { get; set; }
        public string Custom_95_branch { get; set; }
        public string Custom_95_cutting { get; set; }
        public string Custom_100_branch { get; set; }
        public string Custom_100_cutting { get; set; }
        public string Custom_105_branch { get; set; }
        public string Custom_105_cutting { get; set; }

        public string Custom_10_branch { get; set; }
        public string Custom_10_cutting { get; set; }
        public string Custom_15_branch { get; set; }
        public string Custom_15_cutting { get; set; }
        public string Custom_20_branch { get; set; }
        public string Custom_20_cutting { get; set; }
        public string Custom_25_branch { get; set; }
        public string Custom_25_cutting { get; set; }
        public string Custom_75_branch { get; set; }
        public string Custom_75_cutting { get; set; }
        public string Custom_5_Official { get; set; }
        public string Custom_5_UnOfficial { get; set; }
    }

    public class BooksCreateEditViewModel2
    {
        public BooksCreateEditViewModel2(BooksSubCategoriesViewModel _SubCategoriesVM)
        {
            SubCategoriesVM = _SubCategoriesVM;
        }

        public BooksCreateEditViewModel2()
        {

        }

        public string Language_Name { get; set; }
        public string User_Name_Edit { get; set; }
        public string User_Full_Name_Edit { get; set; }
        public string User_Name_Create { get; set; }
        public string User_Full_Name_Create { get; set; }
        public int Kala_id { get; set; }
        public string base_Price { get; set; }
        public string base_Size { get; set; }

        public DateTime? EditDate { get; set; }

        public int BookID { get; set; }
        [Display(Name = "تاریخ اعلام قیمت ")]
        public DateTime? PublishDate { get; set; }

        public BooksSubCategoriesViewModel SubCategoriesVM { get; set; }

        public IEnumerable<TreeViewCategory> Categories { get; set; }

        //[Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        [Display(Name = "عنوان ")]
        [DefaultValue("0")]
        public string Title { get; set; }

        public bool RecentIsPublish { get; set; }

        [Display(Name = "خلاصه")]
        public string Summary { get; set; }

        //[Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        [Display(Name = "قیمت")]
        public int Price { get; set; }

        //[Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        [Display(Name = "موجودی")]
        public int Stock { get; set; }
        public string File { get; set; }

        [Display(Name = "تعداد صفحات")]
        [DefaultValue("0")]
        public int NumOfPages { get; set; }

        [Display(Name = "وزن")]
        [DefaultValue("0")]
        public short Weight { get; set; }

        [Display(Name = "شابک")]
        public string ISBN { get; set; }



        [Display(Name = " مشخصات متقاضی مورد تایید است.")]
        public bool IsPublish { get; set; }


        [Display(Name = "سال انتشار")]
        [DefaultValue("0")]
        public int PublishYear { get; set; }

        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        [Display(Name = "نام کالا")]
        //[DefaultValue("1")]
        public int LanguageID { get; set; }

        //[Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        [Display(Name = "ناشر")]
        // [DefaultValue("1")]
        public int PublisherID { get; set; }

        //[Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        [Display(Name = "نویسندگان")]
        [DefaultValue("1")]
        public int[] AuthorID { get; set; }

        [Display(Name = "مترجمان")]
        [DefaultValue("1")]
        public int[] TranslatorID { get; set; }

        public int[] CategoryID { get; set; }


        public string User_Id_Fk_Create { get; set; }
        //[Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        //[MinLength(10, ErrorMessage="کد ملی یک عدد 10 رقمی!")]
        //[MaxLength(10, ErrorMessage = "کد ملی یک عدد 10 رقمی!")]
        //[RegularExpression(@"[1-9]", ErrorMessage = "کد ملی فقط شامل عدد!")]
        [Display(Name = "کد ملی")]
        public string Pr_National_code { get; set; }
        public string Pr_Save_Date { get; set; }
        public string Pr_Introducing { get; set; }
        public string Pr_Part { get; set; }
        // [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        [Display(Name = "نام")]
        public string Pr_Name { get; set; }
        // [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        [Display(Name = "نام خانوادگی")]
        public string Pr_LastName { get; set; }
        public string Pr_FatherName { get; set; }
        public string Pr_Religion { get; set; }
        public string Pr_Birth_Place { get; set; }
        public string Pr_Birth_Year { get; set; }
        public string Pr_Certificate_No { get; set; }
        public string Pr_Religion2 { get; set; }
        public string Pr_Education_Level { get; set; }
        public string Pr_Corrected { get; set; }
        public string Pr_Education_Locate { get; set; }
        public string Pr_Privious_Job { get; set; }
        public string Pr_Privious_Job_Address { get; set; }
        public string Pr_privious_Job_Tel { get; set; }
        public string Pr_Privious_Job_Manager { get; set; }
        public string Pr_Privious_Job_Date { get; set; }
        public string Pr_Privious_Job_Seperate_Reason { get; set; }
        public string Pr_Work_Job_Exprience { get; set; }
        public string Pr_Privious_Job_Salary { get; set; }
        public string Pr_Request_Salary { get; set; }
        public string Pr_Marital_Status { get; set; }
        public string Pr_Family_Count { get; set; }
        public string Pr_Child_Count { get; set; }
        public string Pr_Girl_Count { get; set; }
        public string Pr_Boy_Count { get; set; }
        public string Pr_Wife_Job { get; set; }
        public string Pr_Father_Job { get; set; }
        public string Pr_Mother_Job { get; set; }
        public string Pr_Qusetion_Home { get; set; }
        public string Pr_Qusetion_Car { get; set; }
        public string Pr_Qusetion_Cart { get; set; }
        public string Pr_Qusetion_Warranty { get; set; }
        public string Pr_Qusetion_Garantor { get; set; }
        public string Pr_Garantor_Address { get; set; }
        public string Pr_Qusetion_Finacial { get; set; }
        public string Pr_Question_SSO { get; set; }
        public string Pr_Question_ICT { get; set; }
        public string Pr_Question_English { get; set; }
        public string Pr_Question_Iron { get; set; }
        public string Pr_Question_Iron_Family { get; set; }
        public string Pr_Question_Tobacco { get; set; }
        public string Pr_Question_Bad_Background { get; set; }
        public string Pr_Home_Address { get; set; }
        public string Pr_Home_Tel { get; set; }
        public string Pr_Mobile { get; set; }
        public string Pr_Job_Desc { get; set; }
        public string Pr_Skill_Desc { get; set; }
        public string Pr_Extra_Desc { get; set; }
        public string Pr_Signature { get; set; }
        public string Pr_Master_Desc { get; set; }
        public string Pr_Master_IQ_Test { get; set; }
        public string Pr_Master_Character_Test { get; set; }
        public string Pr_Master_Addiction_Test { get; set; }
        public string Pr_Police_Clearance { get; set; }

        public float Pr_S1_Value { get; set; }
        public float Pr_S2_Value { get; set; }
        public float Pr_S3_Value { get; set; }
        public float Pr_S4_Value { get; set; }
        [Display(Name = "تست DISC")]
        public int Pr_Test_Down { get; set; }
        public int? Pr_In_Out_Status { get; set; }

        public float Pr_X1 { get; set; }
        public float Pr_X2 { get; set; }
        public float Pr_X3 { get; set; }
        public float Pr_X4 { get; set; }

        public string Pr_Sister { get; set; }
        public string Pr_Brother { get; set; }
        public string Pr_Connect_Type { get; set; }
        public string Pr_Connector_Name { get; set; }
        public string Pr_Iron_Name { get; set; }
        public string Pr_Last_Education { get; set; }
        public string Pr_Year_Education { get; set; }
        public string Pr_Field_Education { get; set; }
        public string Pr_Average_Education { get; set; }
        public string Pr_Univercity { get; set; }
        public string Pr_Soldier_Place { get; set; }
        public string Pr_Soldier_Exempt { get; set; }
        public string Pr_Soldier_Exempt_Type { get; set; }
        public string Pr_Alcoholic { get; set; }
        public string Pr_Why_Load_Background { get; set; }
        public string Pr_Force_Tel { get; set; }
        public string Pr_Car_Type { get; set; }
        public string Pr_Work_With_SSO { get; set; }
        public string Pr_Work_No_SSO { get; set; }
        public string Pr_Have_Job { get; set; }
        public string Pr_Td_Company1 { get; set; }
        public string Pr_Td_Company2 { get; set; }
        public string Pr_Td_Company3 { get; set; }
        public string Pr_Td_Company4 { get; set; }
        public string Pr_Td_Company5 { get; set; }
        public string Pr_Td_From_Year1 { get; set; }
        public string Pr_Td_From_Year2 { get; set; }
        public string Pr_Td_From_Year3 { get; set; }
        public string Pr_Td_From_Year4 { get; set; }
        public string Pr_Td_From_Year5 { get; set; }
        public string Pr_Td_To_Year1 { get; set; }
        public string Pr_Td_To_Year2 { get; set; }
        public string Pr_Td_To_Year3 { get; set; }
        public string Pr_Td_To_Year4 { get; set; }
        public string Pr_Td_To_Year5 { get; set; }
        public string Pr_Td_Position1 { get; set; }
        public string Pr_Td_Position2 { get; set; }
        public string Pr_Td_Position3 { get; set; }
        public string Pr_Td_Position4 { get; set; }
        public string Pr_Td_Position5 { get; set; }
        public string Pr_Td_Reason1 { get; set; }
        public string Pr_Td_Reason2 { get; set; }
        public string Pr_Td_Reason3 { get; set; }
        public string Pr_Td_Reason4 { get; set; }
        public string Pr_Td_Reason5 { get; set; }
        public string Pr_Td_Tel1 { get; set; }
        public string Pr_Td_Tel2 { get; set; }
        public string Pr_Td_Tel3 { get; set; }
        public string Pr_Td_Tel4 { get; set; }
        public string Pr_Td_Tel5 { get; set; }
        public string Pr_Td_Manager1 { get; set; }
        public string Pr_Td_Manager2 { get; set; }
        public string Pr_Td_Manager3 { get; set; }
        public string Pr_Td_Manager4 { get; set; }
        public string Pr_Td_Manager5 { get; set; }
        public string Pr_Td_Salary1 { get; set; }
        public string Pr_Td_Salary2 { get; set; }
        public string Pr_Td_Salary3 { get; set; }
        public string Pr_Td_Salary4 { get; set; }
        public string Pr_Td_Salary5 { get; set; }
        public string Pr_Test_Time { get; set; }
        public string Pr_All_Confimation { get; set; }

        public string Round_Number { get; set; }
        public string cash_load_branch { get; set; }
        public string cash_load_cutting { get; set; }
        public string cash_load_official { get; set; }
        public string cash_load_unofficial { get; set; }

        public string cash_load_5day_branch { get; set; }
        public string cash_load_5day_cutting { get; set; }

        public string cash_load_15day_branch { get; set; }
        public string cash_load_15day_cutting { get; set; }
        public string cash_5_15_official { get; set; }
        public string cash_5_15_unofficial { get; set; }
        public string cash_20_30_official { get; set; }
        public string cash_20_30_unofficial { get; set; }
        public string custom_35_45_branch { get; set; }
        public string custom_35_45_cutting { get; set; }
        public string custom_2month_branch { get; set; }
        public string custom_2month_cutting { get; set; }
        public string custom_2month_official { get; set; }
        public string custom_2month_unofficial { get; set; }
        public string custom_3month_branch { get; set; }
        public string custom_3month_cutting { get; set; }
        public string custom_3month_official { get; set; }
        public string custom_3month_unofficial { get; set; }
        public string custom_4month_official { get; set; }
        public string custom_4month_unofficial { get; set; }
        public string custom_5day_2month_branch { get; set; }
        public string custom_5day_2month_cutting { get; set; }

        public string F_cash_load_branch { get; set; }
        public string F_cash_load_cutting { get; set; }
        public string F_cash_load_official { get; set; }
        public string F_cash_load_unofficial { get; set; }

        public string F_cash_load_5day_branch { get; set; }
        public string F_cash_load_5day_cutting { get; set; }

        public string F_cash_load_15day_branch { get; set; }
        public string F_cash_load_15day_cutting { get; set; }
        public string F_cash_5_15_official { get; set; }
        public string F_cash_5_15_unofficial { get; set; }
        public string F_cash_20_30_official { get; set; }
        public string F_cash_20_30_unofficial { get; set; }
        public string F_custom_35_45_branch { get; set; }
        public string F_custom_35_45_cutting { get; set; }
        public string F_custom_2month_branch { get; set; }
        public string F_custom_2month_cutting { get; set; }
        public string F_custom_2month_official { get; set; }
        public string F_custom_2month_unofficial { get; set; }
        public string F_custom_3month_branch { get; set; }
        public string F_custom_3month_cutting { get; set; }
        public string F_custom_3month_official { get; set; }
        public string F_custom_3month_unofficial { get; set; }
        public string F_custom_4month_official { get; set; }
        public string F_custom_4month_unofficial { get; set; }
        public string F_custom_5day_2month_branch { get; set; }
        public string F_custom_5day_2month_cutting { get; set; }

        public bool Show_cash_load_branch { get; set; }
        public bool Show_cash_load_cutting { get; set; }
        public bool Show_cash_load_official { get; set; }
        public bool Show_cash_load_unofficial { get; set; }

        public bool Show_cash_load_5day_branch { get; set; }
        public bool Show_cash_load_5day_cutting { get; set; }

        public bool Show_cash_load_15day_branch { get; set; }
        public bool Show_cash_load_15day_cutting { get; set; }
        public bool Show_cash_5_15_official { get; set; }
        public bool Show_cash_5_15_unofficial { get; set; }
        public bool Show_cash_20_30_official { get; set; }
        public bool Show_cash_20_30_unofficial { get; set; }
        public bool Show_custom_35_45_branch { get; set; }
        public bool Show_custom_35_45_cutting { get; set; }
        public bool Show_custom_2month_branch { get; set; }
        public bool Show_custom_2month_cutting { get; set; }
        public bool Show_custom_2month_official { get; set; }
        public bool Show_custom_2month_unofficial { get; set; }
        public bool Show_custom_3month_branch { get; set; }
        public bool Show_custom_3month_cutting { get; set; }
        public bool Show_custom_3month_official { get; set; }
        public bool Show_custom_3month_unofficial { get; set; }
        public bool Show_custom_4month_official { get; set; }
        public bool? Show_custom_4month_unofficial { get; set; }
        public bool Show_custom_5day_2month_branch { get; set; }
        public bool Show_custom_5day_2month_cutting { get; set; }
        public string cash_5_15_branch { get; set; }
        public string cash_5_15_cutting { get; set; }
        public string custom_5_30_branch { get; set; }
        public string custom_5_30_cutting { get; set; }
        public bool Show_cash_5_15_branch { get; set; }
        public bool Show_cash_5_15_cutting { get; set; }
        public bool Show_custom_5_30_branch { get; set; }
        public bool Show_custom_5_30_cutting { get; set; }

        public string custom_35_2month_branch { get; set; }
        public string custom_35_2month_cutting { get; set; }
        public string custom_1month_branch { get; set; }
        public string custom_1month_cutting { get; set; }
        public bool Show_custom_35_2month_branch { get; set; }
        public bool Show_custom_35_2month_cutting { get; set; }
        public bool Show_custom_1month_branch { get; set; }
        public bool Show_custom_1month_cutting { get; set; }


        public string Custom_5_branch { get; set; }
        public string Custom_5_cutting { get; set; }
        public bool Show_custom_5_branch { get; set; }
        public bool Show_custom_5_cutting { get; set; }



        public string custom_35_45_official { get; set; }
        public string custom_35_45_unofficial { get; set; }
        public bool Show_custom_35_45_official { get; set; }
        public bool Show_custom_35_45_unofficial { get; set; }


        //==========
        public bool Show_Custom_Fix_5_Official { get; set; }
        public bool Show_Custom_Fix_5_UnOfficial { get; set; }
        public bool Show_Custom_Fix_10_Official { get; set; }
        public bool Show_Custom_Fix_10_UnOfficial { get; set; }
        public bool Show_Custom_Fix_15_Official { get; set; }
        public bool Show_Custom_Fix_15_UnOfficial { get; set; }
        public bool Show_Custom_Fix_20_Official { get; set; }
        public bool Show_Custom_Fix_20_UnOfficial { get; set; }
        public bool Show_Custom_Fix_25_Official { get; set; }
        public bool Show_Custom_Fix_25_UnOfficial { get; set; }
        public bool Show_Custom_Fix_30_Official { get; set; }
        public bool Show_Custom_Fix_30_UnOfficial { get; set; }
        public bool Show_Custom_Fix_35_Official { get; set; }
        public bool Show_Custom_Fix_35_UnOfficial { get; set; }
        public bool Show_Custom_Fix_40_Official { get; set; }
        public bool Show_Custom_Fix_40_UnOfficial { get; set; }
        public bool Show_Custom_Fix_45_Official { get; set; }
        public bool Show_Custom_Fix_45_UnOfficial { get; set; }
        public bool Show_Custom_Fix_75_Official { get; set; }
        public bool Show_Custom_Fix_75_UnOfficial { get; set; }
        public string Custom_Fix_5_Official { get; set; }
        public string Custom_Fix_5_UnOfficial { get; set; }
        public string Custom_Fix_10_Official { get; set; }
        public string Custom_Fix_10_UnOfficial { get; set; }
        public string Custom_Fix_15_Official { get; set; }
        public string Custom_Fix_15_UnOfficial { get; set; }
        public string Custom_Fix_20_Official { get; set; }
        public string Custom_Fix_20_UnOfficial { get; set; }
        public string Custom_Fix_25_Official { get; set; }
        public string Custom_Fix_25_UnOfficial { get; set; }
        public string Custom_Fix_30_Official { get; set; }
        public string Custom_Fix_30_UnOfficial { get; set; }
        public string Custom_Fix_35_Official { get; set; }
        public string Custom_Fix_35_UnOfficial { get; set; }
        public string Custom_Fix_40_Official { get; set; }
        public string Custom_Fix_40_UnOfficial { get; set; }
        public string Custom_Fix_45_Official { get; set; }
        public string Custom_Fix_45_UnOfficial { get; set; }
        public string Custom_Fix_75_Official { get; set; }
        public string Custom_Fix_75_UnOfficial { get; set; }

        public string Custom_5_Official { get; set; }
        public string Custom_5_UnOfficial { get; set; }

    }


    public class DepartmentsSubCategoriesViewModel
    {
        public DepartmentsSubCategoriesViewModel(List<DepartmentTreeViewCategory> _Categories, int[] _CategoryID)
        {
            Categories = _Categories;
            CategoryID = _CategoryID;
        }

        public List<DepartmentTreeViewCategory> Categories { get; set; }
        public int[] CategoryID { get; set; }
    }



    public class BooksSubCategoriesViewModel
    {
        public BooksSubCategoriesViewModel(List<TreeViewCategory> _Categories, int[] _CategoryID)
        {
            Categories = _Categories;
            CategoryID = _CategoryID;
        }

        public List<TreeViewCategory> Categories { get; set; }
        public int[] CategoryID { get; set; }
    }

    public class AuthorList
    {
        public int AuthorID { get; set; }
        public string NameFamily { get; set; }
    }

    public class LanguageList
    {
        public int LanguageID { get; set; }
        [Display(Name = "نام کالا")]
        public string LanguageName { get; set; }
        public string BasePrice { get; set; }
        public int Inside_Outside { get; set; }

        [Display(Name = "وضعیت بروزرسانی")]
        public int Product_Type { get; set; }
        public int Product_Surface { get; set; }

        public int Product_Material { get; set; }

        public int Product_unavailable { get; set; }
        public string Stock_Code { get; set; }

        public int Product_Formul { get; set; }

        public int? Edu_Master { get; set; }

        public int Product_Grade { get; set; }



    }

    public class TranslatorList
    {
        public int TranslatorID { get; set; }
        public string NameFamily { get; set; }
    }

    public class BooksIndexViewModel
    {
        public int BookID { get; set; }
        public int PageNo { get; set; }
        public int LanguageId { get; set; }
        public int PublisherId { get; set; }
        public int PublishYear { get; set; }

        public short Weight { get; set; }
        [Display(Name = "نام کالا")]
        public string Title { get; set; }

        [Display(Name = "وضعیت")]
        public int Price { get; set; }

        [Display(Name = "وضعیت")]
        public int NumOfPages { get; set; }

        [Display(Name = "موجودی")]
        public int Stock { get; set; }

        [Display(Name = "شابک")]
        public string ISBN { get; set; }

        [Display(Name = "جنس کالا")]
        public string Pr_National_code { get; set; }

        [Display(Name = "ناشر")]
        public string PublisherName { get; set; }

        [Display(Name = "تاریخ اعلام ")]
        public DateTime? PublishDate { get; set; }
        public DateTime? EditDate { get; set; }
        [Display(Name = "ساعت")]
        public string PublishDate1 { get; set; }
        [Display(Name = "اعلام کننده")]
        public string User_Full_Name_Create { get; set; }



        [Display(Name = "وضعیت")]
        public bool? IsPublish { get; set; }

        [Display(Name = "نویسندگان")]
        public string Author { get; set; }

        [Display(Name = "مترجمان")]
        public string Translator { get; set; }

        [Display(Name = "دسته بندی ها")]
        public string Category { get; set; }
        [Display(Name = "نام کالا")]
        public string Language { get; set; }

        [Display(Name = "نام کالا")]
        public string Pr_Name { get; set; }

        [Display(Name = "کد کالا")]
        public string Pr_LastName { get; set; }

        public float Pr_S1_Value { get; set; }
        public float Pr_S2_Value { get; set; }
        public float Pr_S3_Value { get; set; }
        public float Pr_S4_Value { get; set; }
        [Display(Name = "تست DISC")]
        public int Pr_Test_Down { get; set; }
        public int? Pr_In_Out_Status { get; set; }
        public float Pr_X1 { get; set; }
        public float Pr_X2 { get; set; }
        public float Pr_X3 { get; set; }
        public float Pr_X4 { get; set; }

        public string Pr_Sister { get; set; }
        public string Pr_Brother { get; set; }
        public string Pr_Connect_Type { get; set; }
        public string Pr_Connector_Name { get; set; }
        public string Pr_Iron_Name { get; set; }
        public string Pr_Last_Education { get; set; }
        public string Pr_Year_Education { get; set; }
        public string Pr_Field_Education { get; set; }
        public string Pr_Average_Education { get; set; }
        public string Pr_Univercity { get; set; }
        public string Pr_Soldier_Place { get; set; }
        public string Pr_Soldier_Exempt { get; set; }
        public string Pr_Soldier_Exempt_Type { get; set; }
        public string Pr_Alcoholic { get; set; }
        public string Pr_Why_Load_Background { get; set; }
        public string Pr_Force_Tel { get; set; }
        public string Pr_Car_Type { get; set; }
        public string Pr_Work_With_SSO { get; set; }
        public string Pr_Work_No_SSO { get; set; }
        public string Pr_Have_Job { get; set; }
        public string Pr_Td_Company1 { get; set; }
        public string Pr_Td_Company2 { get; set; }
        public string Pr_Td_Company3 { get; set; }
        public string Pr_Td_Company4 { get; set; }
        public string Pr_Td_Company5 { get; set; }
        public string Pr_Td_From_Year1 { get; set; }
        public string Pr_Td_From_Year2 { get; set; }
        public string Pr_Td_From_Year3 { get; set; }
        public string Pr_Td_From_Year4 { get; set; }
        public string Pr_Td_From_Year5 { get; set; }
        public string Pr_Td_To_Year1 { get; set; }
        public string Pr_Td_To_Year2 { get; set; }
        public string Pr_Td_To_Year3 { get; set; }
        public string Pr_Td_To_Year4 { get; set; }
        public string Pr_Td_To_Year5 { get; set; }
        public string Pr_Td_Position1 { get; set; }
        public string Pr_Td_Position2 { get; set; }
        public string Pr_Td_Position3 { get; set; }
        public string Pr_Td_Position4 { get; set; }
        public string Pr_Td_Position5 { get; set; }
        public string Pr_Td_Reason1 { get; set; }
        public string Pr_Td_Reason2 { get; set; }
        public string Pr_Td_Reason3 { get; set; }
        public string Pr_Td_Reason4 { get; set; }
        public string Pr_Td_Reason5 { get; set; }
        public string Pr_Td_Tel1 { get; set; }
        public string Pr_Td_Tel2 { get; set; }
        public string Pr_Td_Tel3 { get; set; }
        public string Pr_Td_Tel4 { get; set; }
        public string Pr_Td_Tel5 { get; set; }
        public string Pr_Td_Manager1 { get; set; }
        public string Pr_Td_Manager2 { get; set; }
        public string Pr_Td_Manager3 { get; set; }
        public string Pr_Td_Manager4 { get; set; }
        public string Pr_Td_Manager5 { get; set; }
        public string Pr_Td_Salary1 { get; set; }
        public string Pr_Td_Salary2 { get; set; }
        public string Pr_Td_Salary3 { get; set; }
        public string Pr_Td_Salary4 { get; set; }
        public string Pr_Td_Salary5 { get; set; }
        public string Pr_Test_Time { get; set; }
        public string Pr_All_Confimation { get; set; }

        [Display(Name = "قیمت پایه")]
        public string base_Price { get; set; }

        public string base_Size { get; set; }
        //1
        [Display(Name = "نقد پای بار شاخه")]
        public string cash_load_branch { get; set; }
        //2
        [Display(Name = "نقد پای بار برشی")]
        public string cash_load_cutting { get; set; }
        //3
        [Display(Name = "نقد پای بار رسمی")]
        public string cash_load_official { get; set; }
        //4
        [Display(Name = "نقد پای بار غیر رسمی")]
        public string cash_load_unofficial { get; set; }

        //5
        [Display(Name = "نقد پای بار تا 5 روز شاخه")]
        public string cash_load_5day_branch { get; set; }
        //6
        [Display(Name = "نقد پای بار تا 5 روز برشی")]
        public string cash_load_5day_cutting { get; set; }



        //5
        [Display(Name = "نقد پای بار تا 15 روز شاخه")]
        public string cash_load_15day_branch { get; set; }
        //6
        [Display(Name = "نقد پای بار تا 15 روز برشی")]
        public string cash_load_15day_cutting { get; set; }
        //7
        [Display(Name = "نقد 5 تا 15 روز رسمی")]
        public string cash_5_15_official { get; set; }
        //8
        [Display(Name = "نقد 5 تا 15 روز غیررسمی")]
        public string cash_5_15_unofficial { get; set; }
        //9
        [Display(Name = "نقد 20 تا 30 روز رسمی")]
        public string cash_20_30_official { get; set; }
        //10
        [Display(Name = "نقد 20 تا 30 روز غیررسمی")]
        public string cash_20_30_unofficial { get; set; }
        //11
        [Display(Name = "عرف از 35 الی 45 روز شاخه")]
        public string custom_35_45_branch { get; set; }
        //12
        [Display(Name = "عرف از 35 الی 45 روز برشی")]
        public string custom_35_45_cutting { get; set; }
        //13
        [Display(Name = "عرف 2 ماهه شاخه")]
        public string custom_2month_branch { get; set; }
        //14
        [Display(Name = "عرف 2 ماهه برشی")]
        public string custom_2month_cutting { get; set; }
        //15
        [Display(Name = "عرف 2 ماهه رسمی")]
        public string custom_2month_official { get; set; }
        //16
        [Display(Name = "عرف 2 ماهه غیررسمی")]
        public string custom_2month_unofficial { get; set; }
        //17
        [Display(Name = "عرف 3 ماهه شاخه")]
        public string custom_3month_branch { get; set; }
        //18
        [Display(Name = "عرف 3 ماهه برشی")]
        public string custom_3month_cutting { get; set; }
        //19
        [Display(Name = "عرف 3 ماهه رسمی")]
        public string custom_3month_official { get; set; }
        //20
        [Display(Name = "عرف 3 ماهه غیررسمی")]
        public string custom_3month_unofficial { get; set; }
        //21
        [Display(Name = "عرف 4 ماهه رسمی")]
        public string custom_4month_official { get; set; }
        //22
        [Display(Name = "عرف 4 ماهه غیررسمی")]
        public string custom_4month_unofficial { get; set; }
        //23
        [Display(Name = "عرف از 6 روز تا 15 روز شاخه")]
        public string custom_5day_2month_branch { get; set; }
        //24
        [Display(Name = "عرف از 6 روز تا 15 روز برشی")]
        public string custom_5day_2month_cutting { get; set; }
        //25
        public string cash_5_15_branch { get; set; }
        //26
        public string cash_5_15_cutting { get; set; }
        //27
        public string custom_5_30_branch { get; set; }
        //28
        public string custom_5_30_cutting { get; set; }
        //29
        public string custom_35_2month_branch { get; set; }
        //30
        public string custom_35_2month_cutting { get; set; }
        //31
        public string custom_1month_branch { get; set; }
        //32
        public string custom_1month_cutting { get; set; }

        public string Custom_5_branch { get; set; }
        public string Custom_5_cutting { get; set; }
        public bool Show_custom_5_branch { get; set; }
        public bool Show_custom_5_cutting { get; set; }


        public string custom_35_45_official { get; set; }
        public string custom_35_45_unofficial { get; set; }
        public bool Show_custom_35_45_official { get; set; }
        public bool Show_custom_35_45_unofficial { get; set; }
        //1
        public bool Show_cash_load_branch { get; set; }
        //2
        public bool Show_cash_load_cutting { get; set; }
        //3
        public bool Show_cash_load_official { get; set; }
        //4
        public bool Show_cash_load_unofficial { get; set; }

        //5
        public bool Show_cash_load_5day_branch { get; set; }
        //6
        public bool Show_cash_load_5day_cutting { get; set; }



        //5
        public bool Show_cash_load_15day_branch { get; set; }
        //6
        public bool Show_cash_load_15day_cutting { get; set; }
        //7
        public bool Show_cash_5_15_official { get; set; }
        //8
        public bool Show_cash_5_15_unofficial { get; set; }
        //9
        public bool Show_cash_20_30_official { get; set; }
        //10
        public bool Show_cash_20_30_unofficial { get; set; }
        //11
        public bool Show_custom_35_45_branch { get; set; }
        //12
        public bool Show_custom_35_45_cutting { get; set; }
        //13
        public bool Show_custom_2month_branch { get; set; }
        //14
        public bool Show_custom_2month_cutting { get; set; }
        //15
        public bool Show_custom_2month_official { get; set; }
        //16
        public bool Show_custom_2month_unofficial { get; set; }
        //17
        public bool Show_custom_3month_branch { get; set; }
        //18
        public bool Show_custom_3month_cutting { get; set; }
        //19
        public bool Show_custom_3month_official { get; set; }
        //20
        public bool Show_custom_3month_unofficial { get; set; }
        //21
        public bool Show_custom_4month_official { get; set; }
        //22
        public bool? Show_custom_4month_unofficial { get; set; }
        //23
        public bool Show_custom_5day_2month_branch { get; set; }
        //24
        public bool Show_custom_5day_2month_cutting { get; set; }
        //25
        public bool Show_cash_5_15_branch { get; set; }
        //26
        public bool Show_cash_5_15_cutting { get; set; }
        //27
        public bool Show_custom_5_30_branch { get; set; }
        //28
        public bool Show_custom_5_30_cutting { get; set; }
        //29
        public bool Show_custom_35_2month_branch { get; set; }
        //30
        public bool Show_custom_35_2month_cutting { get; set; }
        //31
        public bool Show_custom_1month_branch { get; set; }
        //32
        public bool Show_custom_1month_cutting { get; set; }



        public int Show_modeling { get; set; }

        public int Product_Validation { get; set; }

        public int inside_outside { get; set; }

        public int Edu_status { get; set; }

        public string Qty1 { get; set; }
        public string stock_name { get; set; }
        public string stock_code { get; set; }
        public string Qty2 { get; set; }
        public string stock_name2 { get; set; }

        public string P_unit1 { get; set; }
        public string P_unit2 { get; set; }

        public string Language_name { get; set; }

        public int Kala_quantity { get; set; }

        //==========
        public bool Show_Custom_Fix_5_Official { get; set; }
        public bool Show_Custom_Fix_5_UnOfficial { get; set; }
        public bool Show_Custom_Fix_10_Official { get; set; }
        public bool Show_Custom_Fix_10_UnOfficial { get; set; }
        public bool Show_Custom_Fix_15_Official { get; set; }
        public bool Show_Custom_Fix_15_UnOfficial { get; set; }
        public bool Show_Custom_Fix_20_Official { get; set; }
        public bool Show_Custom_Fix_20_UnOfficial { get; set; }
        public bool Show_Custom_Fix_25_Official { get; set; }
        public bool Show_Custom_Fix_25_UnOfficial { get; set; }
        public bool Show_Custom_Fix_30_Official { get; set; }
        public bool Show_Custom_Fix_30_UnOfficial { get; set; }
        public bool Show_Custom_Fix_35_Official { get; set; }
        public bool Show_Custom_Fix_35_UnOfficial { get; set; }
        public bool Show_Custom_Fix_40_Official { get; set; }
        public bool Show_Custom_Fix_40_UnOfficial { get; set; }
        public bool Show_Custom_Fix_45_Official { get; set; }
        public bool Show_Custom_Fix_45_UnOfficial { get; set; }
        public bool Show_Custom_Fix_75_Official { get; set; }
        public bool Show_Custom_Fix_75_UnOfficial { get; set; }
        public string Custom_Fix_5_Official { get; set; }
        public string Custom_Fix_5_UnOfficial { get; set; }
        public string Custom_Fix_10_Official { get; set; }
        public string Custom_Fix_10_UnOfficial { get; set; }
        public string Custom_Fix_15_Official { get; set; }
        public string Custom_Fix_15_UnOfficial { get; set; }
        public string Custom_Fix_20_Official { get; set; }
        public string Custom_Fix_20_UnOfficial { get; set; }
        public string Custom_Fix_25_Official { get; set; }
        public string Custom_Fix_25_UnOfficial { get; set; }
        public string Custom_Fix_30_Official { get; set; }
        public string Custom_Fix_30_UnOfficial { get; set; }
        public string Custom_Fix_35_Official { get; set; }
        public string Custom_Fix_35_UnOfficial { get; set; }
        public string Custom_Fix_40_Official { get; set; }
        public string Custom_Fix_40_UnOfficial { get; set; }
        public string Custom_Fix_45_Official { get; set; }
        public string Custom_Fix_45_UnOfficial { get; set; }
        public string Custom_Fix_75_Official { get; set; }
        public string Custom_Fix_75_UnOfficial { get; set; }
    }


    public class BooksAdvancedSearch
    {
        public string Title { get; set; }
        public DateTime? PublishDate { get; set; }
        public string ISBN { get; set; }
        public string Pr_National_code { get; set; }
        public string Author { get; set; }
        public string Publisher { get; set; }
        public string Language { get; set; }
        public string Translator { get; set; }
        public string Category { get; set; }
        public string Pr_Name { get; set; }
        public string Pr_LastName { get; set; }
        public float Pr_S1_Value { get; set; }
        public float Pr_S2_Value { get; set; }
        public float Pr_S3_Value { get; set; }
        public float Pr_S4_Value { get; set; }
        public int Pr_Test_Down { get; set; }
        public int? Pr_In_Out_Status { get; set; }
        public float Pr_X1 { get; set; }
        public float Pr_X2 { get; set; }
        public float Pr_X3 { get; set; }
        public float Pr_X4 { get; set; }

        public string Pr_Sister { get; set; }
        public string Pr_Brother { get; set; }
        public string Pr_Connect_Type { get; set; }
        public string Pr_Connector_Name { get; set; }
        public string Pr_Iron_Name { get; set; }
        public string Pr_Last_Education { get; set; }
        public string Pr_Year_Education { get; set; }
        public string Pr_Field_Education { get; set; }
        public string Pr_Average_Education { get; set; }
        public string Pr_Univercity { get; set; }
        public string Pr_Soldier_Place { get; set; }
        public string Pr_Soldier_Exempt { get; set; }
        public string Pr_Soldier_Exempt_Type { get; set; }
        public string Pr_Alcoholic { get; set; }
        public string Pr_Why_Load_Background { get; set; }
        public string Pr_Force_Tel { get; set; }
        public string Pr_Car_Type { get; set; }
        public string Pr_Work_With_SSO { get; set; }
        public string Pr_Work_No_SSO { get; set; }
        public string Pr_Have_Job { get; set; }
        public string Pr_Td_Company1 { get; set; }
        public string Pr_Td_Company2 { get; set; }
        public string Pr_Td_Company3 { get; set; }
        public string Pr_Td_Company4 { get; set; }
        public string Pr_Td_Company5 { get; set; }
        public string Pr_Td_From_Year1 { get; set; }
        public string Pr_Td_From_Year2 { get; set; }
        public string Pr_Td_From_Year3 { get; set; }
        public string Pr_Td_From_Year4 { get; set; }
        public string Pr_Td_From_Year5 { get; set; }
        public string Pr_Td_To_Year1 { get; set; }
        public string Pr_Td_To_Year2 { get; set; }
        public string Pr_Td_To_Year3 { get; set; }
        public string Pr_Td_To_Year4 { get; set; }
        public string Pr_Td_To_Year5 { get; set; }
        public string Pr_Td_Position1 { get; set; }
        public string Pr_Td_Position2 { get; set; }
        public string Pr_Td_Position3 { get; set; }
        public string Pr_Td_Position4 { get; set; }
        public string Pr_Td_Position5 { get; set; }
        public string Pr_Td_Reason1 { get; set; }
        public string Pr_Td_Reason2 { get; set; }
        public string Pr_Td_Reason3 { get; set; }
        public string Pr_Td_Reason4 { get; set; }
        public string Pr_Td_Reason5 { get; set; }
        public string Pr_Td_Tel1 { get; set; }
        public string Pr_Td_Tel2 { get; set; }
        public string Pr_Td_Tel3 { get; set; }
        public string Pr_Td_Tel4 { get; set; }
        public string Pr_Td_Tel5 { get; set; }
        public string Pr_Td_Manager1 { get; set; }
        public string Pr_Td_Manager2 { get; set; }
        public string Pr_Td_Manager3 { get; set; }
        public string Pr_Td_Manager4 { get; set; }
        public string Pr_Td_Manager5 { get; set; }
        public string Pr_Td_Salary1 { get; set; }
        public string Pr_Td_Salary2 { get; set; }
        public string Pr_Td_Salary3 { get; set; }
        public string Pr_Td_Salary4 { get; set; }
        public string Pr_Td_Salary5 { get; set; }
        public string Pr_Test_Time { get; set; }
        public string Pr_All_Confimation { get; set; }
        public int LanguageID { get; set; }

        public string base_Price { get; set; }

        public string base_Size { get; set; }
        public string cash_load_branch { get; set; }
        public string cash_load_cutting { get; set; }
        public string cash_load_official { get; set; }
        public string cash_load_unofficial { get; set; }

        public string cash_load_5day_branch { get; set; }
        public string cash_load_5day_cutting { get; set; }


        public string cash_load_15day_branch { get; set; }
        public string cash_load_15day_cutting { get; set; }
        public string cash_5_15_official { get; set; }
        public string cash_5_15_unofficial { get; set; }
        public string cash_20_30_official { get; set; }
        public string cash_20_30_unofficial { get; set; }
        public string custom_35_45_branch { get; set; }
        public string custom_35_45_cutting { get; set; }
        public string custom_2month_branch { get; set; }
        public string custom_2month_cutting { get; set; }
        public string custom_2month_official { get; set; }
        public string custom_2month_unofficial { get; set; }
        public string custom_3month_branch { get; set; }
        public string custom_3month_cutting { get; set; }
        public string custom_3month_official { get; set; }
        public string custom_3month_unofficial { get; set; }
        public string custom_4month_official { get; set; }
        public string custom_4month_unofficial { get; set; }
        public string custom_5day_2month_branch { get; set; }
        public string custom_5day_2month_cutting { get; set; }

        public bool Show_cash_load_branch { get; set; }
        public bool Show_cash_load_cutting { get; set; }
        public bool Show_cash_load_official { get; set; }
        public bool Show_cash_load_unofficial { get; set; }

        public bool Show_cash_load_5day_branch { get; set; }
        public bool Show_cash_load_5day_cutting { get; set; }


        public bool Show_cash_load_15day_branch { get; set; }
        public bool Show_cash_load_15day_cutting { get; set; }
        public bool Show_cash_5_15_official { get; set; }
        public bool Show_cash_5_15_unofficial { get; set; }
        public bool Show_cash_20_30_official { get; set; }
        public bool Show_cash_20_30_unofficial { get; set; }
        public bool Show_custom_35_45_branch { get; set; }
        public bool Show_custom_35_45_cutting { get; set; }
        public bool Show_custom_2month_branch { get; set; }
        public bool Show_custom_2month_cutting { get; set; }
        public bool Show_custom_2month_official { get; set; }
        public bool Show_custom_2month_unofficial { get; set; }
        public bool Show_custom_3month_branch { get; set; }
        public bool Show_custom_3month_cutting { get; set; }
        public bool Show_custom_3month_official { get; set; }
        public bool Show_custom_3month_unofficial { get; set; }
        public bool Show_custom_4month_official { get; set; }
        public bool? Show_custom_4month_unofficial { get; set; }
        public bool Show_custom_5day_2month_branch { get; set; }
        public bool Show_custom_5day_2month_cutting { get; set; }
        public string cash_5_15_branch { get; set; }
        public string cash_5_15_cutting { get; set; }
        public string custom_5_30_branch { get; set; }
        public string custom_5_30_cutting { get; set; }
        public bool Show_cash_5_15_branch { get; set; }
        public bool Show_cash_5_15_cutting { get; set; }
        public bool Show_custom_5_30_branch { get; set; }
        public bool Show_custom_5_30_cutting { get; set; }

        public string custom_35_2month_branch { get; set; }
        public string custom_35_2month_cutting { get; set; }
        public string custom_1month_branch { get; set; }
        public string custom_1month_cutting { get; set; }


        public string Custom_5_branch { get; set; }
        public string Custom_5_cutting { get; set; }
        public bool Show_custom_5_branch { get; set; }
        public bool Show_custom_5_cutting { get; set; }
        public bool Show_custom_35_2month_branch { get; set; }
        public bool Show_custom_35_2month_cutting { get; set; }
        public bool Show_custom_1month_branch { get; set; }
        public bool Show_custom_1month_cutting { get; set; }


        public string custom_35_45_official { get; set; }
        public string custom_35_45_unofficial { get; set; }
        public bool Show_custom_35_45_official { get; set; }
        public bool Show_custom_35_45_unofficial { get; set; }
        //=============
        public bool Show_Custom_Fix_5_Official { get; set; }
        public bool Show_Custom_Fix_5_UnOfficial { get; set; }
        public bool Show_Custom_Fix_10_Official { get; set; }
        public bool Show_Custom_Fix_10_UnOfficial { get; set; }
        public bool Show_Custom_Fix_15_Official { get; set; }
        public bool Show_Custom_Fix_15_UnOfficial { get; set; }
        public bool Show_Custom_Fix_20_Official { get; set; }
        public bool Show_Custom_Fix_20_UnOfficial { get; set; }
        public bool Show_Custom_Fix_25_Official { get; set; }
        public bool Show_Custom_Fix_25_UnOfficial { get; set; }
        public bool Show_Custom_Fix_30_Official { get; set; }
        public bool Show_Custom_Fix_30_UnOfficial { get; set; }
        public bool Show_Custom_Fix_35_Official { get; set; }
        public bool Show_Custom_Fix_35_UnOfficial { get; set; }
        public bool Show_Custom_Fix_40_Official { get; set; }
        public bool Show_Custom_Fix_40_UnOfficial { get; set; }
        public bool Show_Custom_Fix_45_Official { get; set; }
        public bool Show_Custom_Fix_45_UnOfficial { get; set; }
        public bool Show_Custom_Fix_75_Official { get; set; }
        public bool Show_Custom_Fix_75_UnOfficial { get; set; }
        public string Custom_Fix_5_Official { get; set; }
        public string Custom_Fix_5_UnOfficial { get; set; }
        public string Custom_Fix_10_Official { get; set; }
        public string Custom_Fix_10_UnOfficial { get; set; }
        public string Custom_Fix_15_Official { get; set; }
        public string Custom_Fix_15_UnOfficial { get; set; }
        public string Custom_Fix_20_Official { get; set; }
        public string Custom_Fix_20_UnOfficial { get; set; }
        public string Custom_Fix_25_Official { get; set; }
        public string Custom_Fix_25_UnOfficial { get; set; }
        public string Custom_Fix_30_Official { get; set; }
        public string Custom_Fix_30_UnOfficial { get; set; }
        public string Custom_Fix_35_Official { get; set; }
        public string Custom_Fix_35_UnOfficial { get; set; }
        public string Custom_Fix_40_Official { get; set; }
        public string Custom_Fix_40_UnOfficial { get; set; }
        public string Custom_Fix_45_Official { get; set; }
        public string Custom_Fix_45_UnOfficial { get; set; }
        public string Custom_Fix_75_Official { get; set; }
        public string Custom_Fix_75_UnOfficial { get; set; }

    }

    public class ReadAllBook
    {
        public int BookID { get; set; }
        public string Title { get; set; }
        public string Summary { get; set; }
        public int Price { get; set; }
        public int Stock { get; set; }
        public int NumOfPages { get; set; }
        public short Weight { get; set; }
        public string ISBN { get; set; }
        public string Pr_National_code { get; set; }
        public string Pr_Name { get; set; }
        public string Pr_LastName { get; set; }
        public bool IsPublish { get; set; }
        public int PublishYear { get; set; }
        public string LanguageName { get; set; }
        public string PublisherName { get; set; }
        public string Authors { get; set; }
        public string Translators { get; set; }
        public string Categories { get; set; }
        public DateTime? PublishDate { get; set; }
        public byte[] Image { get; set; }

        public float Pr_S1_Value { get; set; }
        public float Pr_S2_Value { get; set; }
        public float Pr_S3_Value { get; set; }
        public float Pr_S4_Value { get; set; }
        public int Pr_Test_Down { get; set; }
        public int? Pr_In_Out_Status { get; set; }
        public float Pr_X1 { get; set; }
        public float Pr_X2 { get; set; }
        public float Pr_X3 { get; set; }
        public float Pr_X4 { get; set; }

        public string Pr_Sister { get; set; }
        public string Pr_Brother { get; set; }
        public string Pr_Connect_Type { get; set; }
        public string Pr_Connector_Name { get; set; }
        public string Pr_Iron_Name { get; set; }
        public string Pr_Last_Education { get; set; }
        public string Pr_Year_Education { get; set; }
        public string Pr_Field_Education { get; set; }
        public string Pr_Average_Education { get; set; }
        public string Pr_Univercity { get; set; }
        public string Pr_Soldier_Place { get; set; }
        public string Pr_Soldier_Exempt { get; set; }
        public string Pr_Soldier_Exempt_Type { get; set; }
        public string Pr_Alcoholic { get; set; }
        public string Pr_Why_Load_Background { get; set; }
        public string Pr_Force_Tel { get; set; }
        public string Pr_Car_Type { get; set; }
        public string Pr_Work_With_SSO { get; set; }
        public string Pr_Work_No_SSO { get; set; }
        public string Pr_Have_Job { get; set; }
        public string Pr_Td_Company1 { get; set; }
        public string Pr_Td_Company2 { get; set; }
        public string Pr_Td_Company3 { get; set; }
        public string Pr_Td_Company4 { get; set; }
        public string Pr_Td_Company5 { get; set; }
        public string Pr_Td_From_Year1 { get; set; }
        public string Pr_Td_From_Year2 { get; set; }
        public string Pr_Td_From_Year3 { get; set; }
        public string Pr_Td_From_Year4 { get; set; }
        public string Pr_Td_From_Year5 { get; set; }
        public string Pr_Td_To_Year1 { get; set; }
        public string Pr_Td_To_Year2 { get; set; }
        public string Pr_Td_To_Year3 { get; set; }
        public string Pr_Td_To_Year4 { get; set; }
        public string Pr_Td_To_Year5 { get; set; }
        public string Pr_Td_Position1 { get; set; }
        public string Pr_Td_Position2 { get; set; }
        public string Pr_Td_Position3 { get; set; }
        public string Pr_Td_Position4 { get; set; }
        public string Pr_Td_Position5 { get; set; }
        public string Pr_Td_Reason1 { get; set; }
        public string Pr_Td_Reason2 { get; set; }
        public string Pr_Td_Reason3 { get; set; }
        public string Pr_Td_Reason4 { get; set; }
        public string Pr_Td_Reason5 { get; set; }
        public string Pr_Td_Tel1 { get; set; }
        public string Pr_Td_Tel2 { get; set; }
        public string Pr_Td_Tel3 { get; set; }
        public string Pr_Td_Tel4 { get; set; }
        public string Pr_Td_Tel5 { get; set; }
        public string Pr_Td_Manager1 { get; set; }
        public string Pr_Td_Manager2 { get; set; }
        public string Pr_Td_Manager3 { get; set; }
        public string Pr_Td_Manager4 { get; set; }
        public string Pr_Td_Manager5 { get; set; }
        public string Pr_Td_Salary1 { get; set; }
        public string Pr_Td_Salary2 { get; set; }
        public string Pr_Td_Salary3 { get; set; }
        public string Pr_Td_Salary4 { get; set; }
        public string Pr_Td_Salary5 { get; set; }
        public string Pr_Test_Time { get; set; }
        public string Pr_All_Confimation { get; set; }

        public string cash_load_branch { get; set; }
        public string cash_load_cutting { get; set; }
        public string cash_load_official { get; set; }
        public string cash_load_unofficial { get; set; }

        public string cash_load_5day_branch { get; set; }
        public string cash_load_5day_cutting { get; set; }


        public string cash_load_15day_branch { get; set; }
        public string cash_load_15day_cutting { get; set; }
        public string cash_5_15_official { get; set; }
        public string cash_5_15_unofficial { get; set; }
        public string cash_20_30_official { get; set; }
        public string cash_20_30_unofficial { get; set; }
        public string custom_35_45_branch { get; set; }
        public string custom_35_45_cutting { get; set; }
        public string custom_2month_branch { get; set; }
        public string custom_2month_cutting { get; set; }
        public string custom_2month_official { get; set; }
        public string custom_2month_unofficial { get; set; }
        public string custom_3month_branch { get; set; }
        public string custom_3month_cutting { get; set; }
        public string custom_3month_official { get; set; }
        public string custom_3month_unofficial { get; set; }
        public string custom_4month_official { get; set; }
        public string custom_4month_unofficial { get; set; }
        public string custom_5day_2month_branch { get; set; }
        public string custom_5day_2month_cutting { get; set; }

        public bool Show_cash_load_branch { get; set; }
        public bool Show_cash_load_cutting { get; set; }
        public bool Show_cash_load_official { get; set; }
        public bool Show_cash_load_unofficial { get; set; }
        public bool Show_cash_load_5day_branch { get; set; }
        public bool Show_cash_load_5day_cutting { get; set; }


        public bool Show_cash_load_15day_branch { get; set; }
        public bool Show_cash_load_15day_cutting { get; set; }
        public bool Show_cash_5_15_official { get; set; }
        public bool Show_cash_5_15_unofficial { get; set; }
        public bool Show_cash_20_30_official { get; set; }
        public bool Show_cash_20_30_unofficial { get; set; }
        public bool Show_custom_35_45_branch { get; set; }
        public bool Show_custom_35_45_cutting { get; set; }
        public bool Show_custom_2month_branch { get; set; }
        public bool Show_custom_2month_cutting { get; set; }
        public bool Show_custom_2month_official { get; set; }
        public bool Show_custom_2month_unofficial { get; set; }
        public bool Show_custom_3month_branch { get; set; }
        public bool Show_custom_3month_cutting { get; set; }
        public bool Show_custom_3month_official { get; set; }
        public bool Show_custom_3month_unofficial { get; set; }
        public bool Show_custom_4month_official { get; set; }
        public bool Show_custom_4month_unofficial { get; set; }
        public bool Show_custom_5day_2month_branch { get; set; }
        public bool Show_custom_5day_2month_cutting { get; set; }
        public string cash_5_15_branch { get; set; }
        public string cash_5_15_cutting { get; set; }
        public string custom_5_30_branch { get; set; }
        public string custom_5_30_cutting { get; set; }
        public bool Show_cash_5_15_branch { get; set; }
        public bool Show_cash_5_15_cutting { get; set; }
        public bool Show_custom_5_30_branch { get; set; }
        public bool Show_custom_5_30_cutting { get; set; }

        public string custom_35_2month_branch { get; set; }
        public string custom_35_2month_cutting { get; set; }
        public string custom_1month_branch { get; set; }
        public string custom_1month_cutting { get; set; }
        public bool Show_custom_35_2month_branch { get; set; }
        public bool Show_custom_35_2month_cutting { get; set; }
        public bool Show_custom_1month_branch { get; set; }
        public bool Show_custom_1month_cutting { get; set; }

        public string Custom_5_branch { get; set; }
        public string Custom_5_cutting { get; set; }
        public bool Show_custom_5_branch { get; set; }
        public bool Show_custom_5_cutting { get; set; }


        public string custom_35_45_official { get; set; }
        public string custom_35_45_unofficial { get; set; }
        public bool Show_custom_35_45_official { get; set; }
        public bool Show_custom_35_45_unofficial { get; set; }
        //=======
        public bool Show_Custom_Fix_5_Official { get; set; }
        public bool Show_Custom_Fix_5_UnOfficial { get; set; }
        public bool Show_Custom_Fix_10_Official { get; set; }
        public bool Show_Custom_Fix_10_UnOfficial { get; set; }
        public bool Show_Custom_Fix_15_Official { get; set; }
        public bool Show_Custom_Fix_15_UnOfficial { get; set; }
        public bool Show_Custom_Fix_20_Official { get; set; }
        public bool Show_Custom_Fix_20_UnOfficial { get; set; }
        public bool Show_Custom_Fix_25_Official { get; set; }
        public bool Show_Custom_Fix_25_UnOfficial { get; set; }
        public bool Show_Custom_Fix_30_Official { get; set; }
        public bool Show_Custom_Fix_30_UnOfficial { get; set; }
        public bool Show_Custom_Fix_35_Official { get; set; }
        public bool Show_Custom_Fix_35_UnOfficial { get; set; }
        public bool Show_Custom_Fix_40_Official { get; set; }
        public bool Show_Custom_Fix_40_UnOfficial { get; set; }
        public bool Show_Custom_Fix_45_Official { get; set; }
        public bool Show_Custom_Fix_45_UnOfficial { get; set; }
        public bool Show_Custom_Fix_75_Official { get; set; }
        public bool Show_Custom_Fix_75_UnOfficial { get; set; }
        public string Custom_Fix_5_Official { get; set; }
        public string Custom_Fix_5_UnOfficial { get; set; }
        public string Custom_Fix_10_Official { get; set; }
        public string Custom_Fix_10_UnOfficial { get; set; }
        public string Custom_Fix_15_Official { get; set; }
        public string Custom_Fix_15_UnOfficial { get; set; }
        public string Custom_Fix_20_Official { get; set; }
        public string Custom_Fix_20_UnOfficial { get; set; }
        public string Custom_Fix_25_Official { get; set; }
        public string Custom_Fix_25_UnOfficial { get; set; }
        public string Custom_Fix_30_Official { get; set; }
        public string Custom_Fix_30_UnOfficial { get; set; }
        public string Custom_Fix_35_Official { get; set; }
        public string Custom_Fix_35_UnOfficial { get; set; }
        public string Custom_Fix_40_Official { get; set; }
        public string Custom_Fix_40_UnOfficial { get; set; }
        public string Custom_Fix_45_Official { get; set; }
        public string Custom_Fix_45_UnOfficial { get; set; }
        public string Custom_Fix_75_Official { get; set; }
        public string Custom_Fix_75_UnOfficial { get; set; }
    }

    public class LanguageViewModel


    {
        public int LanguageID { get; set; }
        [Display(Name = "نام کالا")]
        public string LanguageName { get; set; }

        public string Round_Number { get; set; }
        // [Range(0, 1000000000, ErrorMessage = "عدد خارج از محدوده")]
        // [RegularExpression("[@" ^[0 - 9]{8, 11}$", ErrorMessage = "کاراکترهای مجاز فقط عدد ، + و % می باشد و باید با عدد شروع شود و باید با عدد تمام شود!!! !")]
        [RegularExpression(@"^[./+-?%*0-9]{1,50}$", ErrorMessage = "کاراکترهای مجاز فقط عدد ، . و + و % می باشد و باید با عدد شروع شود و باید با عدد تمام شود!!! !")]
        public string cash_load_branch { get; set; }
        [RegularExpression(@"^[./+-?%*0-9]{1,50}$", ErrorMessage = "کاراکترهای مجاز فقط عدد ، . و + و % می باشد و باید با عدد شروع شود و باید با عدد تمام شود!!! !")]
        public string cash_load_cutting { get; set; }
        [RegularExpression(@"^[./+-?%*0-9]{1,50}$", ErrorMessage = "کاراکترهای مجاز فقط عدد ، . و + و % می باشد و باید با عدد شروع شود و باید با عدد تمام شود!!! !")]
        public string cash_load_official { get; set; }
        [RegularExpression(@"^[./+-?%*0-9]{1,50}$", ErrorMessage = "کاراکترهای مجاز فقط عدد ، . و + و % می باشد و باید با عدد شروع شود و باید با عدد تمام شود!!! !")]
        public string cash_load_unofficial { get; set; }
        [RegularExpression(@"^[./+-?%*0-9]{1,50}$", ErrorMessage = "کاراکترهای مجاز فقط عدد ، . و + و % می باشد و باید با عدد شروع شود و باید با عدد تمام شود!!! !")]

        public string cash_load_5day_branch { get; set; }
        [RegularExpression(@"^[./+-?%*0-9]{1,50}$", ErrorMessage = "کاراکترهای مجاز فقط عدد ، . و + و % می باشد و باید با عدد شروع شود و باید با عدد تمام شود!!! !")]
        public string cash_load_5day_cutting { get; set; }
        [RegularExpression(@"^[./+-?%*0-9]{1,50}$", ErrorMessage = "کاراکترهای مجاز فقط عدد ، . و + و % می باشد و باید با عدد شروع شود و باید با عدد تمام شود!!! !")]


        public string cash_load_15day_branch { get; set; }
        [RegularExpression(@"^[./+-?%*0-9]{1,50}$", ErrorMessage = "کاراکترهای مجاز فقط عدد ، . و + و % می باشد و باید با عدد شروع شود و باید با عدد تمام شود!!! !")]
        public string cash_load_15day_cutting { get; set; }
        [RegularExpression(@"^[./+-?%*0-9]{1,50}$", ErrorMessage = "کاراکترهای مجاز فقط عدد ، . و + و % می باشد و باید با عدد شروع شود و باید با عدد تمام شود!!! !")]

        public string cash_5_15_official { get; set; }
        [RegularExpression(@"^[./+-?%*0-9]{1,50}$", ErrorMessage = "کاراکترهای مجاز فقط عدد ، . و + و % می باشد و باید با عدد شروع شود و باید با عدد تمام شود!!! !")]
        public string cash_5_15_unofficial { get; set; }
        [RegularExpression(@"^[./+-?%*0-9]{1,50}$", ErrorMessage = "کاراکترهای مجاز فقط عدد ، . و + و % می باشد و باید با عدد شروع شود و باید با عدد تمام شود!!! !")]
        public string cash_20_30_official { get; set; }
        [RegularExpression(@"^[./+-?%*0-9]{1,50}$", ErrorMessage = "کاراکترهای مجاز فقط عدد ، . و + و % می باشد و باید با عدد شروع شود و باید با عدد تمام شود!!! !")]
        public string cash_20_30_unofficial { get; set; }
        [RegularExpression(@"^[./+-?%*0-9]{1,50}$", ErrorMessage = "کاراکترهای مجاز فقط عدد ، . و + و % می باشد و باید با عدد شروع شود و باید با عدد تمام شود!!! !")]
        public string custom_35_45_branch { get; set; }
        [RegularExpression(@"^[./+-?%*0-9]{1,50}$", ErrorMessage = "کاراکترهای مجاز فقط عدد ، . و + و % می باشد و باید با عدد شروع شود و باید با عدد تمام شود!!! !")]
        public string custom_35_45_cutting { get; set; }
        [RegularExpression(@"^[./+-?%*0-9]{1,50}$", ErrorMessage = "کاراکترهای مجاز فقط عدد ، . و + و % می باشد و باید با عدد شروع شود و باید با عدد تمام شود!!! !")]

        public string custom_2month_branch { get; set; }
        [RegularExpression(@"^[./+-?%*0-9]{1,50}$", ErrorMessage = "کاراکترهای مجاز فقط عدد ، . و + و % می باشد و باید با عدد شروع شود و باید با عدد تمام شود!!! !")]
        public string custom_2month_cutting { get; set; }
        [RegularExpression(@"^[./+-?%*0-9]{1,50}$", ErrorMessage = "کاراکترهای مجاز فقط عدد ، . و + و % می باشد و باید با عدد شروع شود و باید با عدد تمام شود!!! !")]
        public string custom_2month_official { get; set; }
        [RegularExpression(@"^[./+-?%*0-9]{1,50}$", ErrorMessage = "کاراکترهای مجاز فقط عدد ، . و + و % می باشد و باید با عدد شروع شود و باید با عدد تمام شود!!! !")]
        public string custom_2month_unofficial { get; set; }
        [RegularExpression(@"^[./+-?%*0-9]{1,50}$", ErrorMessage = "کاراکترهای مجاز فقط عدد ، . و + و % می باشد و باید با عدد شروع شود و باید با عدد تمام شود!!! !")]
        public string custom_3month_branch { get; set; }
        [RegularExpression(@"^[./+-?%*0-9]{1,50}$", ErrorMessage = "کاراکترهای مجاز فقط عدد ، . و + و % می باشد و باید با عدد شروع شود و باید با عدد تمام شود!!! !")]
        public string custom_3month_cutting { get; set; }
        [RegularExpression(@"^[./+-?%*0-9]{1,50}$", ErrorMessage = "کاراکترهای مجاز فقط عدد ، . و + و % می باشد و باید با عدد شروع شود و باید با عدد تمام شود!!! !")]

        public string custom_3month_official { get; set; }
        [RegularExpression(@"^[./+-?%*0-9]{1,50}$", ErrorMessage = "کاراکترهای مجاز فقط عدد ، . و + و % می باشد و باید با عدد شروع شود و باید با عدد تمام شود!!! !")]
        public string custom_3month_unofficial { get; set; }
        [RegularExpression(@"^[./+-?%*0-9]{1,50}$", ErrorMessage = "کاراکترهای مجاز فقط عدد ، . و + و % می باشد و باید با عدد شروع شود و باید با عدد تمام شود!!! !")]
        public string custom_4month_official { get; set; }
        [RegularExpression(@"^[./+-?%*0-9]{1,50}$", ErrorMessage = "کاراکترهای مجاز فقط عدد ، . و + و % می باشد و باید با عدد شروع شود و باید با عدد تمام شود!!! !")]
        public string custom_4month_unofficial { get; set; }
        [RegularExpression(@"^[./+-?%*0-9]{1,50}$", ErrorMessage = "کاراکترهای مجاز فقط عدد ، . و + و % می باشد و باید با عدد شروع شود و باید با عدد تمام شود!!! !")]
        public string custom_5day_2month_branch { get; set; }
        [RegularExpression(@"^[./+-?%*0-9]{1,50}$", ErrorMessage = "کاراکترهای مجاز فقط عدد ، . و + و % می باشد و باید با عدد شروع شود و باید با عدد تمام شود!!! !")]
        public string custom_5day_2month_cutting { get; set; }

        //[RegularExpression(@"[1-9,+,%]", ErrorMessage = "کاراکترهای مجاز فقط عدد ، + و % می باشد و باید با عدد شروع شود و باید با عدد تمام شود!!! !")]

        public bool Show_cash_load_branch { get; set; }
        public bool Show_cash_load_cutting { get; set; }
        public bool Show_cash_load_official { get; set; }
        public bool Show_cash_load_unofficial { get; set; }

        public bool Show_cash_load_5day_branch { get; set; }
        public bool Show_cash_load_5day_cutting { get; set; }


        public bool Show_cash_load_15day_branch { get; set; }
        public bool Show_cash_load_15day_cutting { get; set; }
        public bool Show_cash_5_15_official { get; set; }
        public bool Show_cash_5_15_unofficial { get; set; }
        public bool Show_cash_20_30_official { get; set; }
        public bool Show_cash_20_30_unofficial { get; set; }
        public bool Show_custom_35_45_branch { get; set; }
        public bool Show_custom_35_45_cutting { get; set; }
        public bool Show_custom_2month_branch { get; set; }
        public bool Show_custom_2month_cutting { get; set; }
        public bool Show_custom_2month_official { get; set; }
        public bool Show_custom_2month_unofficial { get; set; }
        public bool Show_custom_3month_branch { get; set; }
        public bool Show_custom_3month_cutting { get; set; }
        public bool Show_custom_3month_official { get; set; }
        public bool Show_custom_3month_unofficial { get; set; }
        public bool Show_custom_4month_official { get; set; }
        public bool Show_custom_4month_unofficial { get; set; }
        public bool Show_custom_5day_2month_branch { get; set; }
        public bool Show_custom_5day_2month_cutting { get; set; }
        [RegularExpression(@"^[./+-?%*0-9]{1,50}$", ErrorMessage = "کاراکترهای مجاز فقط عدد ، . و + و % می باشد و باید با عدد شروع شود و باید با عدد تمام شود!!! !")]
        public string cash_5_15_branch { get; set; }
        [RegularExpression(@"^[./+-?%*0-9]{1,50}$", ErrorMessage = "کاراکترهای مجاز فقط عدد ، . و + و % می باشد و باید با عدد شروع شود و باید با عدد تمام شود!!! !")]
        public string cash_5_15_cutting { get; set; }
        [RegularExpression(@"^[./+-?'%*0-9]{1,50}$", ErrorMessage = "کاراکترهای مجاز فقط عدد ، . و + و % می باشد و باید با عدد شروع شود و باید با عدد تمام شود!!! !")]
        public string custom_5_30_branch { get; set; }
        [RegularExpression(@"^[./+-?%*0-9]{1,50}$", ErrorMessage = "کاراکترهای مجاز فقط عدد ، . و + و % می باشد و باید با عدد شروع شود و باید با عدد تمام شود!!! !")]
        public string custom_5_30_cutting { get; set; }
        public bool Show_cash_5_15_branch { get; set; }
        public bool Show_cash_5_15_cutting { get; set; }
        public bool Show_custom_5_30_branch { get; set; }
        public bool Show_custom_5_30_cutting { get; set; }

        [RegularExpression(@"^[.+%0-9]{1,20}$", ErrorMessage = "کاراکترهای مجاز فقط عدد ، . و + و % می باشد و باید با عدد شروع شود و باید با عدد تمام شود!!! !")]
        public string custom_35_2month_branch { get; set; }
        [RegularExpression(@"^[.+%0-9]{1,20}$", ErrorMessage = "کاراکترهای مجاز فقط عدد ، . و + و % می باشد و باید با عدد شروع شود و باید با عدد تمام شود!!! !")]
        public string custom_35_2month_cutting { get; set; }
        [RegularExpression(@"^[.+%0-9]{1,20}$", ErrorMessage = "کاراکترهای مجاز فقط عدد ، . و + و % می باشد و باید با عدد شروع شود و باید با عدد تمام شود!!! !")]
        public string custom_1month_branch { get; set; }
        [RegularExpression(@"^[.+%0-9]{1,20}$", ErrorMessage = "کاراکترهای مجاز فقط عدد ، . و + و % می باشد و باید با عدد شروع شود و باید با عدد تمام شود!!! !")]
        public string custom_1month_cutting { get; set; }

        public string Custom_5_branch { get; set; }
        public string Custom_5_cutting { get; set; }
        public bool Show_custom_5_branch { get; set; }
        public bool Show_custom_5_cutting { get; set; }
        public bool Show_custom_35_2month_branch { get; set; }
        public bool Show_custom_35_2month_cutting { get; set; }
        public bool Show_custom_1month_branch { get; set; }
        public bool Show_custom_1month_cutting { get; set; }


        public string custom_35_45_official { get; set; }
        public string custom_35_45_unofficial { get; set; }
        public bool Show_custom_35_45_official { get; set; }
        public bool Show_custom_35_45_unofficial { get; set; }


        public int Inside_Outside { get; set; }

        public int Show_model { get; set; }

        [Required(ErrorMessage = "انتخاب شکل کالا الزامی است.")]
        public int Product_Type { get; set; }
        [Required(ErrorMessage = "انتخاب گرید کالا الزامی است.")]
        public int Product_Grade { get; set; }
        [Required(ErrorMessage = "انتخاب سطح کالا الزامی است.")]
        public int Product_Surface { get; set; }
        [Required(ErrorMessage = "انتخاب سازنده کالا الزامی است.")]
        public int Product_Maker { get; set; }

        [Required(ErrorMessage = "انتخاب نوع ماده الزامی است.")]
        public int Product_Material { get; set; }
        [Required(ErrorMessage = "انتخاب مشخصه کالا الزامی است.")]
        public int Product_Steel { get; set; }
        [Required(ErrorMessage = "انتخاب سایز کالا الزامی است.")]
        public int Product_Size { get; set; }
        public int Product_unavailable { get; set; }
        public virtual List<Book> Books { get; set; }
        ////////////////////////////////////////////////////////////
        public string Stock_Code { get; set; }
        public int Is_Formul_Model { get; set; }
        public int Weight_Range { get; set; }
        public int Buy_Time { get; set; }

        public int Buy_Type { get; set; }




        public string Edu_User_Id_Fk { get; set; }
        public string Edu_Industrial_Usage { get; set; }
        public string Edu_Replacement_Products { get; set; }

        public string Edu_Heat_Treatment { get; set; }
        public string Edu_Hardness_Product { get; set; }
        public string Edu_Percentage_Elements { get; set; }
        public string Edu_Another_Name { get; set; }
        public string Edu_Physical_Properties { get; set; }
        public string Edu_Mechanical_Properties { get; set; }
        public string Edu_Symbol { get; set; }
        public string Edu_Production_Standard { get; set; }
        public int Edu_Education_Status { get; set; }
        public string Edu_Material_No { get; set; }
        public string Edu_Mat1 { get; set; }
        public string Edu_Min1 { get; set; }
        public string Edu_Max1 { get; set; }
        public string Edu_Mat2 { get; set; }
        public string Edu_Min2 { get; set; }
        public string Edu_Max2 { get; set; }
        public string Edu_Mat3 { get; set; }
        public string Edu_Min3 { get; set; }
        public string Edu_Max3 { get; set; }
        public string Edu_Mat4 { get; set; }
        public string Edu_Min4 { get; set; }
        public string Edu_Max4 { get; set; }
        public string Edu_Mat5 { get; set; }
        public string Edu_Min5 { get; set; }
        public string Edu_Max5 { get; set; }
        public string Edu_Mat6 { get; set; }
        public string Edu_Min6 { get; set; }
        public string Edu_Max6 { get; set; }
        public string Edu_Mat7 { get; set; }
        public string Edu_Min7 { get; set; }
        public string Edu_Max7 { get; set; }
        public string Edu_Mat8 { get; set; }
        public string Edu_Min8 { get; set; }
        public string Edu_Max8 { get; set; }
        public string Edu_Mat9 { get; set; }
        public string Edu_Min9 { get; set; }
        public string Edu_Max9 { get; set; }
        public string Edu_Mat10 { get; set; }
        public string Edu_Min10 { get; set; }
        public string Edu_Max10 { get; set; }
        public string Edu_Mat11 { get; set; }
        public string Edu_Min11 { get; set; }
        public string Edu_Max11 { get; set; }
        public string Edu_Mat12 { get; set; }
        public string Edu_Min12 { get; set; }
        public string Edu_Max12 { get; set; }
        public string Edu_Mat13 { get; set; }
        public string Edu_Min13 { get; set; }
        public string Edu_Max13 { get; set; }
        public string Edu_Mat14 { get; set; }
        public string Edu_Min14 { get; set; }
        public string Edu_Max14 { get; set; }
        public string Edu_Mat15 { get; set; }
        public string Edu_Min15 { get; set; }
        public string Edu_Max15 { get; set; }
        public string Edu_Mat16 { get; set; }
        public string Edu_Min16 { get; set; }
        public string Edu_Max16 { get; set; }
        public string Edu_Mat17 { get; set; }
        public string Edu_Min17 { get; set; }
        public string Edu_Max17 { get; set; }
        public string Edu_Mat18 { get; set; }
        public string Edu_Min18 { get; set; }
        public string Edu_Max18 { get; set; }
        public string Edu_Mat19 { get; set; }
        public string Edu_Min19 { get; set; }
        public string Edu_Max19 { get; set; }
        public string Edu_Mat20 { get; set; }
        public string Edu_Min20 { get; set; }
        public string Edu_Max20 { get; set; }
        public string Edu_Mat21 { get; set; }
        public string Edu_Min21 { get; set; }
        public string Edu_Max21 { get; set; }
        public string Edu_Mat22 { get; set; }
        public string Edu_Min22 { get; set; }
        public string Edu_Max22 { get; set; }
        public string Edu_Mat23 { get; set; }
        public string Edu_Min23 { get; set; }
        public string Edu_Max23 { get; set; }
        public string Edu_Mat24 { get; set; }
        public string Edu_Min24 { get; set; }
        public string Edu_Max24 { get; set; }
        public string Edu_Mat25 { get; set; }
        public string Edu_Min25 { get; set; }
        public string Edu_Max25 { get; set; }
        public string Edu_Surrender_Strength1 { get; set; }
        public string Edu_Ultimate_Strength1 { get; set; }
        public string Edu_Relative_Strength1 { get; set; }
        public string Edu_Impact_Strength1 { get; set; }
        public string Edu_Hardship { get; set; }
        public string Edu_Property { get; set; }

        public string Edu_Surrender_Strength2 { get; set; }
        public string Edu_Ultimate_Strength2 { get; set; }
        public string Edu_Relative_Strength2 { get; set; }
        public string Edu_Impact_Strength2 { get; set; }
        public string Edu_FilePath1 { get; set; }
        public string Edu_FilePath2 { get; set; }
        public string Edu_FileName1 { get; set; }
        public string Edu_FileName2 { get; set; }
        public IFormFile Edu_File1 { get; set; }
        public IFormFile Edu_File2 { get; set; }
        //=============
        public bool Show_Custom_Fix_5_Official { get; set; }
        public bool Show_Custom_Fix_5_UnOfficial { get; set; }
        public bool Show_Custom_Fix_10_Official { get; set; }
        public bool Show_Custom_Fix_10_UnOfficial { get; set; }
        public bool Show_Custom_Fix_15_Official { get; set; }
        public bool Show_Custom_Fix_15_UnOfficial { get; set; }
        public bool Show_Custom_Fix_20_Official { get; set; }
        public bool Show_Custom_Fix_20_UnOfficial { get; set; }
        public bool Show_Custom_Fix_25_Official { get; set; }
        public bool Show_Custom_Fix_25_UnOfficial { get; set; }
        public bool Show_Custom_Fix_30_Official { get; set; }
        public bool Show_Custom_Fix_30_UnOfficial { get; set; }
        public bool Show_Custom_Fix_35_Official { get; set; }
        public bool Show_Custom_Fix_35_UnOfficial { get; set; }
        public bool Show_Custom_Fix_40_Official { get; set; }
        public bool Show_Custom_Fix_40_UnOfficial { get; set; }
        public bool Show_Custom_Fix_45_Official { get; set; }
        public bool Show_Custom_Fix_45_UnOfficial { get; set; }
        public bool Show_Custom_Fix_75_Official { get; set; }
        public bool Show_Custom_Fix_75_UnOfficial { get; set; }



        public bool Show_Custom_2_branch { get; set; }
        public bool Show_Custom_2_cutting { get; set; }
        public bool Show_Custom_3_branch { get; set; }
        public bool Show_Custom_3_cutting { get; set; }
        public bool Show_Custom_4_branch { get; set; }
        public bool Show_Custom_4_cutting { get; set; }
        public bool Show_Custom_50_branch { get; set; }
        public bool Show_Custom_50_cutting { get; set; }
        public bool Show_Custom_55_branch { get; set; }
        public bool Show_Custom_55_cutting { get; set; }
        public bool Show_Custom_65_branch { get; set; }
        public bool Show_Custom_65_cutting { get; set; }
        public bool Show_Custom_70_branch { get; set; }
        public bool Show_Custom_70_cutting { get; set; }
        public bool Show_Custom_80_branch { get; set; }
        public bool Show_Custom_80_cutting { get; set; }
        public bool Show_Custom_85_branch { get; set; }
        public bool Show_Custom_85_cutting { get; set; }
        public bool Show_Custom_95_branch { get; set; }
        public bool Show_Custom_95_cutting { get; set; }
        public bool Show_Custom_100_branch { get; set; }
        public bool Show_Custom_100_cutting { get; set; }
        public bool Show_Custom_105_branch { get; set; }
        public bool Show_Custom_105_cutting { get; set; }


        public bool Show_Custom_10_branch { get; set; }
        public bool Show_Custom_10_cutting { get; set; }
        public bool Show_Custom_15_branch { get; set; }
        public bool Show_Custom_15_cutting { get; set; }
        public bool Show_Custom_20_branch { get; set; }
        public bool Show_Custom_20_cutting { get; set; }
        public bool Show_Custom_25_branch { get; set; }
        public bool Show_Custom_25_cutting { get; set; }
        public bool Show_Custom_75_branch { get; set; }
        public bool Show_Custom_75_cutting { get; set; }


        public bool Show_Custom_5_Official { get; set; }
        public bool Show_Custom_5_UnOfficial { get; set; }



        public string Custom_Fix_5_Official { get; set; }
        public string Custom_Fix_5_UnOfficial { get; set; }
        public string Custom_Fix_10_Official { get; set; }
        public string Custom_Fix_10_UnOfficial { get; set; }
        public string Custom_Fix_15_Official { get; set; }
        public string Custom_Fix_15_UnOfficial { get; set; }
        public string Custom_Fix_20_Official { get; set; }
        public string Custom_Fix_20_UnOfficial { get; set; }
        public string Custom_Fix_25_Official { get; set; }
        public string Custom_Fix_25_UnOfficial { get; set; }
        public string Custom_Fix_30_Official { get; set; }
        public string Custom_Fix_30_UnOfficial { get; set; }
        public string Custom_Fix_35_Official { get; set; }
        public string Custom_Fix_35_UnOfficial { get; set; }
        public string Custom_Fix_40_Official { get; set; }
        public string Custom_Fix_40_UnOfficial { get; set; }
        public string Custom_Fix_45_Official { get; set; }
        public string Custom_Fix_45_UnOfficial { get; set; }
        public string Custom_Fix_75_Official { get; set; }
        public string Custom_Fix_75_UnOfficial { get; set; }

        public string Custom_2_branch { get; set; }
        public string Custom_2_cutting { get; set; }
        public string Custom_3_branch { get; set; }
        public string Custom_3_cutting { get; set; }
        public string Custom_4_branch { get; set; }
        public string Custom_4_cutting { get; set; }
        public string Custom_50_branch { get; set; }
        public string Custom_50_cutting { get; set; }
        public string Custom_55_branch { get; set; }
        public string Custom_55_cutting { get; set; }
        public string Custom_65_branch { get; set; }
        public string Custom_65_cutting { get; set; }
        public string Custom_70_branch { get; set; }
        public string Custom_70_cutting { get; set; }
        public string Custom_80_branch { get; set; }
        public string Custom_80_cutting { get; set; }
        public string Custom_85_branch { get; set; }
        public string Custom_85_cutting { get; set; }
        public string Custom_95_branch { get; set; }
        public string Custom_95_cutting { get; set; }
        public string Custom_100_branch { get; set; }
        public string Custom_100_cutting { get; set; }
        public string Custom_105_branch { get; set; }
        public string Custom_105_cutting { get; set; }


        public string Custom_10_branch { get; set; }
        public string Custom_10_cutting { get; set; }
        public string Custom_15_branch { get; set; }
        public string Custom_15_cutting { get; set; }
        public string Custom_20_branch { get; set; }
        public string Custom_20_cutting { get; set; }
        public string Custom_25_branch { get; set; }
        public string Custom_25_cutting { get; set; }
        public string Custom_75_branch { get; set; }
        public string Custom_75_cutting { get; set; }

        public string Custom_5_Official { get; set; }
        public string Custom_5_UnOfficial { get; set; }

    }

    public class CitiesViewModel
    {


        [Display(Name = "استان")]
        public int ProvinceID { get; set; }

        [Display(Name = "شهر")]
        public int CityID { get; set; }
        public string CityName { get; set; }

    }

    public class UserList
    {
        [Display(Name = "کلمه عبور فعلی")]
        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        [DataType(DataType.Password)]
        public string OldPassword { get; set; }

        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        [StringLength(100, ErrorMessage = "{0} باید دارای حداقل {2} کاراکتر و حداکثر دارای {1} کاراکتر باشد.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "کلمه عبور جدید")]
        public string NewPassword { get; set; }

        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "کلمه عبور وارد شده با تکرار کلمه عبور مطابقت ندارد.")]
        [Display(Name = "تکرار کلمه عبور جدید")]
        public string ConfirmPassword { get; set; }





        public string Id { get; set; }
        [Display(Name = "نام کاربری")]
        public string UserName { get; set; }
        public string NormalizedUserName { get; set; }
        public string Email { get; set; }
        public string NormalizedEmail { get; set; }
        public Boolean EmailConfirmed { get; set; }

        public string SecurityStamp { get; set; }
        public string ConcurrencyStamp { get; set; }
        public string PhoneNumber { get; set; }
        public string PhoneNumber2 { get; set; }
        public string Internal_Phone { get; set; }
        public Boolean PhoneNumberConfirmed { get; set; }
        public Boolean TwoFactorEnabled { get; set; }
        public DateTimeOffset? LockoutEnd { get; set; }
        public Boolean LockoutEnabled { get; set; }
        public int AccessFailedCount { get; set; }
        public DateTime? BirthDate { get; set; }
        [Display(Name = "نام")]
        public string FirstName { get; set; }
        [Display(Name = "نام خانوادگی")]
        public string LastName { get; set; }
        public string Image { get; set; }
        public Boolean IsActive { get; set; }
        public DateTime? LastVisitDateTime { get; set; }
        public DateTime? RegisterDate { get; set; }
        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        [Display(Name = "نوع کاربر")]
        public string UserRole { get; set; }
        public string Price_buy_manager { get; set; }
    }

    public class UserListEditName
    {
        [Display(Name = "کلمه عبور فعلی")]
        //[Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        [DataType(DataType.Password)]
        public string OldPassword { get; set; }

        //[Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        [StringLength(100, ErrorMessage = "{0} باید دارای حداقل {2} کاراکتر و حداکثر دارای {1} کاراکتر باشد.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "کلمه عبور جدید")]
        public string NewPassword { get; set; }

        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "کلمه عبور وارد شده با تکرار کلمه عبور مطابقت ندارد.")]
        [Display(Name = "تکرار کلمه عبور جدید")]
        public string ConfirmPassword { get; set; }


        public string PasswordHash { get; set; }


        public string Id { get; set; }
        [Display(Name = "نام کاربری")]
        public string UserName { get; set; }
        public string NormalizedUserName { get; set; }
        public string Email { get; set; }
        public string NormalizedEmail { get; set; }
        public Boolean EmailConfirmed { get; set; }

        public string SecurityStamp { get; set; }
        public string ConcurrencyStamp { get; set; }
        public string PhoneNumber { get; set; }
        public string PhoneNumber2 { get; set; }
        public string Internal_Phone { get; set; }

        public Boolean PhoneNumberConfirmed { get; set; }
        public Boolean TwoFactorEnabled { get; set; }
        public DateTimeOffset? LockoutEnd { get; set; }
        public Boolean LockoutEnabled { get; set; }
        public int AccessFailedCount { get; set; }
        public DateTime? BirthDate { get; set; }
        [Display(Name = "نام")]
        public string FirstName { get; set; }
        [Display(Name = "نام خانوادگی")]
        public string LastName { get; set; }
        public string Image { get; set; }
        public Boolean? IsActive { get; set; }
        public DateTime? LastVisitDateTime { get; set; }
        public DateTime? RegisterDate { get; set; }
        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        [Display(Name = "نوع کاربر")]
        public string UserRole { get; set; }

        public string Price_buy_manager { get; set; }
        public string Mobile_Number { get; set; }
        public string Personal_Code { get; set; }
        public string Personel_Manager_Id_Fk { get; set; }
        public string UserOffice { get; set; }



    }








    public class BookIdsViewModel
    {

        public int[] BooktIds { get; set; }
    }

    public class RequestsViewModel
    {


        public int Req_Id { get; set; }
        [Display(Name = "درخواست کننده")]
        public string Req_Requster_Name { get; set; }
        [Display(Name = "تاریخ درخواست")]
        public DateTime? Req_Request_Date { get; set; }
        public int Req_Prod_Id_fk { get; set; }
        [Display(Name = "وضعیت")]
        public int Req_Status { get; set; }
        public int Req_Type { get; set; }
        [Display(Name = "شرح درخواست")]
        public string Req_Desc { get; set; }
        public string Req_User_Id_Fk { get; set; }
        [Display(Name = "تاریخ پاسخ ")]
        public DateTime? Req_Answer_Date { get; set; }
        public string Req_Answer_User_Id { get; set; }
        [Display(Name = "پاسخ دهنده")]
        public string Req_Answer_User_Full_Name { get; set; }
        [Display(Name = "شرح پاسخ ")]
        public string Req_Answer_Desc { get; set; }

        public string Req_Prod_Name { get; set; }
        public string Req_Size { get; set; }
        public string Req_Count { get; set; }
        public string Req_Weigth { get; set; }
        public string Req_Sell_Area { get; set; }

        public string Req_Aswer_Price { get; set; }
        public string Req_Aswer_Price2 { get; set; }
        public string Req_Aswer_Price3 { get; set; }

        public string Req_Aswer_Price4 { get; set; }
        public string Req_Aswer_Price5 { get; set; }
        public string Req_Aswer_Price6 { get; set; }


        public string Req_Aswer_Price_comment { get; set; }
        public string Req_Aswer_Price_comment2 { get; set; }
        public string Req_Aswer_Price_comment3 { get; set; }


        public string Req_Aswer_Price_comment4 { get; set; }
        public string Req_Aswer_Price_comment5 { get; set; }
        public string Req_Aswer_Price_comment6 { get; set; }


        public string Req_Maker { get; set; }
        public long Reporter_Price1_Official_Unofficial { get; set; }
        public long Reporter_Price2_Official_Unofficial { get; set; }
        public long Reporter_Price3_Official_Unofficial { get; set; }

        public long Reporter_Price4_Official_Unofficial { get; set; }
        public long Reporter_Price5_Official_Unofficial { get; set; }
        public long Reporter_Price6_Official_Unofficial { get; set; }


        public long Price1 { get; set; }
        public long Price2 { get; set; }
        public long Price3 { get; set; }
        public long Price4 { get; set; }
        public long Price5 { get; set; }
        public long Price6 { get; set; }



        public int Tax_type { get; set; }
        public int Model_type { get; set; }
        public int Price_Index { get; set; }
        public int Resource_Index { get; set; }





        public string Round_Number { get; set; }
        public string cash_load_branch { get; set; }
        public string cash_load_cutting { get; set; }
        public string cash_load_official { get; set; }
        public string cash_load_unofficial { get; set; }
        public string cash_load_5day_branch { get; set; }
        public string cash_load_5day_cutting { get; set; }
        public string cash_load_15day_branch { get; set; }
        public string cash_load_15day_cutting { get; set; }
        public string cash_5_15_official { get; set; }
        public string cash_5_15_unofficial { get; set; }
        public string cash_20_30_official { get; set; }
        public string cash_20_30_unofficial { get; set; }
        public string custom_35_45_branch { get; set; }
        public string custom_35_45_cutting { get; set; }
        public string custom_2month_branch { get; set; }
        public string custom_2month_cutting { get; set; }
        public string custom_2month_official { get; set; }
        public string custom_2month_unofficial { get; set; }
        public string custom_3month_branch { get; set; }
        public string custom_3month_cutting { get; set; }
        public string custom_3month_official { get; set; }
        public string custom_3month_unofficial { get; set; }
        public string custom_4month_official { get; set; }
        public string custom_4month_unofficial { get; set; }
        public string custom_5day_2month_branch { get; set; }
        public string custom_5day_2month_cutting { get; set; }

        public string F_cash_load_branch { get; set; }
        public string F_cash_load_cutting { get; set; }
        public string F_cash_load_official { get; set; }
        public string F_cash_load_unofficial { get; set; }
        public string F_cash_load_5day_branch { get; set; }
        public string F_cash_load_5day_cutting { get; set; }
        public string F_cash_load_15day_branch { get; set; }
        public string F_cash_load_15day_cutting { get; set; }
        public string F_cash_5_15_official { get; set; }
        public string F_cash_5_15_unofficial { get; set; }
        public string F_cash_20_30_official { get; set; }
        public string F_cash_20_30_unofficial { get; set; }
        public string F_custom_35_45_branch { get; set; }
        public string F_custom_35_45_cutting { get; set; }
        public string F_custom_2month_branch { get; set; }
        public string F_custom_2month_cutting { get; set; }
        public string F_custom_2month_official { get; set; }
        public string F_custom_2month_unofficial { get; set; }
        public string F_custom_3month_branch { get; set; }
        public string F_custom_3month_cutting { get; set; }
        public string F_custom_3month_official { get; set; }
        public string F_custom_3month_unofficial { get; set; }
        public string F_custom_4month_official { get; set; }
        public string F_custom_4month_unofficial { get; set; }
        public string F_custom_5day_2month_branch { get; set; }
        public string F_custom_5day_2month_cutting { get; set; }

        public bool Show_cash_load_branch { get; set; }
        public bool Show_cash_load_cutting { get; set; }
        public bool Show_cash_load_official { get; set; }
        public bool Show_cash_load_unofficial { get; set; }

        public bool Show_cash_load_5day_branch { get; set; }
        public bool Show_cash_load_5day_cutting { get; set; }



        public bool Show_cash_load_15day_branch { get; set; }
        public bool Show_cash_load_15day_cutting { get; set; }
        public bool Show_cash_5_15_official { get; set; }
        public bool Show_cash_5_15_unofficial { get; set; }
        public bool Show_cash_20_30_official { get; set; }
        public bool Show_cash_20_30_unofficial { get; set; }
        public bool Show_custom_35_45_branch { get; set; }
        public bool Show_custom_35_45_cutting { get; set; }
        public bool Show_custom_2month_branch { get; set; }
        public bool Show_custom_2month_cutting { get; set; }
        public bool Show_custom_2month_official { get; set; }
        public bool Show_custom_2month_unofficial { get; set; }
        public bool Show_custom_3month_branch { get; set; }
        public bool Show_custom_3month_cutting { get; set; }
        public bool Show_custom_3month_official { get; set; }
        public bool Show_custom_3month_unofficial { get; set; }
        public bool Show_custom_4month_official { get; set; }
        public bool? Show_custom_4month_unofficial { get; set; }
        public bool Show_custom_5day_2month_branch { get; set; }
        public bool Show_custom_5day_2month_cutting { get; set; }
        public string cash_5_15_branch { get; set; }
        public string cash_5_15_cutting { get; set; }
        public string custom_5_30_branch { get; set; }
        public string custom_5_30_cutting { get; set; }
        public bool Show_cash_5_15_branch { get; set; }
        public bool Show_cash_5_15_cutting { get; set; }
        public bool Show_custom_5_30_branch { get; set; }
        public bool Show_custom_5_30_cutting { get; set; }

        public string custom_35_2month_branch { get; set; }
        public string custom_35_2month_cutting { get; set; }
        public string custom_1month_branch { get; set; }
        public string custom_1month_cutting { get; set; }

        public string Custom_5_branch { get; set; }
        public string Custom_5_cutting { get; set; }
        public bool Show_custom_5_branch { get; set; }
        public bool Show_custom_5_cutting { get; set; }
        public bool Show_custom_35_2month_branch { get; set; }
        public bool Show_custom_35_2month_cutting { get; set; }
        public bool Show_custom_1month_branch { get; set; }
        public bool Show_custom_1month_cutting { get; set; }


        public string custom_35_45_official { get; set; }
        public string custom_35_45_unofficial { get; set; }
        public bool Show_custom_35_45_official { get; set; }
        public bool Show_custom_35_45_unofficial { get; set; }




        public string Req_Resource_Name1 { get; set; }
        public string Req_Resource_Name2 { get; set; }
        public string Req_Resource_Name3 { get; set; }
        public string Req_Resource_Name4 { get; set; }
        public string Req_Resource_Name5 { get; set; }
        public string Req_Resource_Name6 { get; set; }

        public int Req_Prod_Type1 { get; set; }
        public int Req_Prod_Type2 { get; set; }
        public int Req_Prod_Type3 { get; set; }
        public int Req_Prod_Type4 { get; set; }
        public int Req_Prod_Type5 { get; set; }
        public int Req_Prod_Type6 { get; set; }

        public string CurrentComment { get; set; }
        public int CurrentType { get; set; }
        public int? CurrentUnit { get; set; }

        public string Current_Resource_Name { get; set; }
        public string Req_My_Description { get; set; }
        public string Req_Cutting_Size { get; set; }
        public string Req_Full_Size { get; set; }
        public string Req_Usage { get; set; }

        public string Req_Buyer_Id_Fk { get; set; }
        public string Req_No { get; set; }


        public string Req_Manager_Id_Fk { get; set; }
        public string Req_Prod_Code { get; set; }


        public string Req_No2 { get; set; }
        public string Req_No3 { get; set; }

        public int Req_Serial { get; set; }
        [Display(Name = "تاریخ ارجاع")]
        public DateTime? Req_refer_Date { get; set; }
        public string Req_refer_User_Id { get; set; }
        [Display(Name = "ارجاع دهنده")]
        public string Req_refer_User_Full_Name { get; set; }
        public string Req_Manager_User_Full_Name { get; set; }
        public string Req_Sale_User_Full_Name { get; set; }
        public string Req_Sale_User_Id { get; set; }

        public int? Req_Prod_Unit1 { get; set; }
        public int? Req_Prod_Unit2 { get; set; }
        public int? Req_Prod_Unit3 { get; set; }
        public int? Req_Prod_Unit4 { get; set; }
        public int? Req_Prod_Unit5 { get; set; }
        public int? Req_Prod_Unit6 { get; set; }
        //=========
        public bool Show_Custom_Fix_5_Official { get; set; }
        public bool Show_Custom_Fix_5_UnOfficial { get; set; }
        public bool Show_Custom_Fix_10_Official { get; set; }
        public bool Show_Custom_Fix_10_UnOfficial { get; set; }
        public bool Show_Custom_Fix_15_Official { get; set; }
        public bool Show_Custom_Fix_15_UnOfficial { get; set; }
        public bool Show_Custom_Fix_20_Official { get; set; }
        public bool Show_Custom_Fix_20_UnOfficial { get; set; }
        public bool Show_Custom_Fix_25_Official { get; set; }
        public bool Show_Custom_Fix_25_UnOfficial { get; set; }
        public bool Show_Custom_Fix_30_Official { get; set; }
        public bool Show_Custom_Fix_30_UnOfficial { get; set; }
        public bool Show_Custom_Fix_35_Official { get; set; }
        public bool Show_Custom_Fix_35_UnOfficial { get; set; }
        public bool Show_Custom_Fix_40_Official { get; set; }
        public bool Show_Custom_Fix_40_UnOfficial { get; set; }
        public bool Show_Custom_Fix_45_Official { get; set; }
        public bool Show_Custom_Fix_45_UnOfficial { get; set; }
        public bool Show_Custom_Fix_75_Official { get; set; }
        public bool Show_Custom_Fix_75_UnOfficial { get; set; }
        public string Custom_Fix_5_Official { get; set; }
        public string Custom_Fix_5_UnOfficial { get; set; }
        public string Custom_Fix_10_Official { get; set; }
        public string Custom_Fix_10_UnOfficial { get; set; }
        public string Custom_Fix_15_Official { get; set; }
        public string Custom_Fix_15_UnOfficial { get; set; }
        public string Custom_Fix_20_Official { get; set; }
        public string Custom_Fix_20_UnOfficial { get; set; }
        public string Custom_Fix_25_Official { get; set; }
        public string Custom_Fix_25_UnOfficial { get; set; }
        public string Custom_Fix_30_Official { get; set; }
        public string Custom_Fix_30_UnOfficial { get; set; }
        public string Custom_Fix_35_Official { get; set; }
        public string Custom_Fix_35_UnOfficial { get; set; }
        public string Custom_Fix_40_Official { get; set; }
        public string Custom_Fix_40_UnOfficial { get; set; }
        public string Custom_Fix_45_Official { get; set; }
        public string Custom_Fix_45_UnOfficial { get; set; }
        public string Custom_Fix_75_Official { get; set; }
        public string Custom_Fix_75_UnOfficial { get; set; }


        public string Custom_2_branch { get; set; }
        public string Custom_2_cutting { get; set; }
        public string Custom_3_branch { get; set; }
        public string Custom_3_cutting { get; set; }
        public string Custom_4_branch { get; set; }
        public string Custom_4_cutting { get; set; }
        public string Custom_50_branch { get; set; }
        public string Custom_50_cutting { get; set; }
        public string Custom_55_branch { get; set; }
        public string Custom_55_cutting { get; set; }
        public string Custom_65_branch { get; set; }
        public string Custom_65_cutting { get; set; }
        public string Custom_70_branch { get; set; }
        public string Custom_70_cutting { get; set; }
        public string Custom_80_branch { get; set; }
        public string Custom_80_cutting { get; set; }
        public string Custom_85_branch { get; set; }
        public string Custom_85_cutting { get; set; }
        public string Custom_95_branch { get; set; }
        public string Custom_95_cutting { get; set; }
        public string Custom_100_branch { get; set; }
        public string Custom_100_cutting { get; set; }
        public string Custom_105_branch { get; set; }
        public string Custom_105_cutting { get; set; }


        public string Custom_10_branch { get; set; }
        public string Custom_10_cutting { get; set; }
        public string Custom_15_branch { get; set; }
        public string Custom_15_cutting { get; set; }
        public string Custom_20_branch { get; set; }
        public string Custom_20_cutting { get; set; }
        public string Custom_25_branch { get; set; }
        public string Custom_25_cutting { get; set; }
        public string Custom_75_branch { get; set; }
        public string Custom_75_cutting { get; set; }

        public string Custom_5_Official { get; set; }
        public string Custom_5_UnOfficial { get; set; }

        public bool Show_Custom_2_branch { get; set; }
        public bool Show_Custom_2_cutting { get; set; }
        public bool Show_Custom_3_branch { get; set; }
        public bool Show_Custom_3_cutting { get; set; }
        public bool Show_Custom_4_branch { get; set; }
        public bool Show_Custom_4_cutting { get; set; }
        public bool Show_Custom_50_branch { get; set; }
        public bool Show_Custom_50_cutting { get; set; }
        public bool Show_Custom_55_branch { get; set; }
        public bool Show_Custom_55_cutting { get; set; }
        public bool Show_Custom_65_branch { get; set; }
        public bool Show_Custom_65_cutting { get; set; }
        public bool Show_Custom_70_branch { get; set; }
        public bool Show_Custom_70_cutting { get; set; }
        public bool Show_Custom_80_branch { get; set; }
        public bool Show_Custom_80_cutting { get; set; }
        public bool Show_Custom_85_branch { get; set; }
        public bool Show_Custom_85_cutting { get; set; }
        public bool Show_Custom_95_branch { get; set; }
        public bool Show_Custom_95_cutting { get; set; }
        public bool Show_Custom_100_branch { get; set; }
        public bool Show_Custom_100_cutting { get; set; }
        public bool Show_Custom_105_branch { get; set; }
        public bool Show_Custom_105_cutting { get; set; }


        public bool Show_Custom_10_branch { get; set; }
        public bool Show_Custom_10_cutting { get; set; }
        public bool Show_Custom_15_branch { get; set; }
        public bool Show_Custom_15_cutting { get; set; }
        public bool Show_Custom_20_branch { get; set; }
        public bool Show_Custom_20_cutting { get; set; }
        public bool Show_Custom_25_branch { get; set; }
        public bool Show_Custom_25_cutting { get; set; }
        public bool Show_Custom_75_branch { get; set; }
        public bool Show_Custom_75_cutting { get; set; }


        public bool Show_Custom_5_Official { get; set; }
        public bool Show_Custom_5_UnOfficial { get; set; }

    }

    public class Product_SizesViewModel
    {

        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        [Display(Name = "نوع")]
        public int PS_Type_Id_FK { get; set; }


        public int PS_Id { get; set; }
        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        [Display(Name = "سایز")]
        public string PS_Title { get; set; }
        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        [Display(Name = "شکل کالا")]
        public string PS_Type_Title { get; set; }

    }

    public class EducationsViewModel

    {
        public int Edu_Id { get; set; }
        public int Edu_Product_Id_Fk { get; set; }

        public string Edu_Industrial_Usage { get; set; }
        public string Edu_Replacement_Products { get; set; }
        public string Edu_Heat_Treatment { get; set; }
        public string Edu_Hardness_Product { get; set; }
        public string Edu_Percentage_Elements { get; set; }
        public string Edu_Another_Name { get; set; }
        public string Edu_Physical_Properties { get; set; }
        public string Edu_Mechanical_Properties { get; set; }
        public string Edu_Symbol { get; set; }
        public string Edu_Production_Standard { get; set; }
        public int Edu_Education_Status { get; set; }
        public string Edu_User_Id_Fk { get; set; }
        public string Edu_Material_No { get; set; }
        public string Edu_Mat1 { get; set; }
        public string Edu_Min1 { get; set; }
        public string Edu_Max1 { get; set; }
        public string Edu_Mat2 { get; set; }
        public string Edu_Min2 { get; set; }
        public string Edu_Max2 { get; set; }
        public string Edu_Mat3 { get; set; }
        public string Edu_Min3 { get; set; }
        public string Edu_Max3 { get; set; }
        public string Edu_Mat4 { get; set; }
        public string Edu_Min4 { get; set; }
        public string Edu_Max4 { get; set; }
        public string Edu_Mat5 { get; set; }
        public string Edu_Min5 { get; set; }
        public string Edu_Max5 { get; set; }
        public string Edu_Mat6 { get; set; }
        public string Edu_Min6 { get; set; }
        public string Edu_Max6 { get; set; }
        public string Edu_Mat7 { get; set; }
        public string Edu_Min7 { get; set; }
        public string Edu_Max7 { get; set; }
        public string Edu_Mat8 { get; set; }
        public string Edu_Min8 { get; set; }
        public string Edu_Max8 { get; set; }
        public string Edu_Mat9 { get; set; }
        public string Edu_Min9 { get; set; }
        public string Edu_Max9 { get; set; }
        public string Edu_Mat10 { get; set; }
        public string Edu_Min10 { get; set; }
        public string Edu_Max10 { get; set; }
        public string Edu_Mat11 { get; set; }
        public string Edu_Min11 { get; set; }
        public string Edu_Max11 { get; set; }
        public string Edu_Mat12 { get; set; }
        public string Edu_Min12 { get; set; }
        public string Edu_Max12 { get; set; }
        public string Edu_Mat13 { get; set; }
        public string Edu_Min13 { get; set; }
        public string Edu_Max13 { get; set; }
        public string Edu_Mat14 { get; set; }
        public string Edu_Min14 { get; set; }
        public string Edu_Max14 { get; set; }
        public string Edu_Mat15 { get; set; }
        public string Edu_Min15 { get; set; }
        public string Edu_Max15 { get; set; }
        public string Edu_Mat16 { get; set; }
        public string Edu_Min16 { get; set; }
        public string Edu_Max16 { get; set; }
        public string Edu_Mat17 { get; set; }
        public string Edu_Min17 { get; set; }
        public string Edu_Max17 { get; set; }
        public string Edu_Mat18 { get; set; }
        public string Edu_Min18 { get; set; }
        public string Edu_Max18 { get; set; }
        public string Edu_Mat19 { get; set; }
        public string Edu_Min19 { get; set; }
        public string Edu_Max19 { get; set; }
        public string Edu_Mat20 { get; set; }
        public string Edu_Min20 { get; set; }
        public string Edu_Max20 { get; set; }
        public string Edu_Mat21 { get; set; }
        public string Edu_Min21 { get; set; }
        public string Edu_Max21 { get; set; }
        public string Edu_Mat22 { get; set; }
        public string Edu_Min22 { get; set; }
        public string Edu_Max22 { get; set; }
        public string Edu_Mat23 { get; set; }
        public string Edu_Min23 { get; set; }
        public string Edu_Max23 { get; set; }
        public string Edu_Mat24 { get; set; }
        public string Edu_Min24 { get; set; }
        public string Edu_Max24 { get; set; }
        public string Edu_Mat25 { get; set; }
        public string Edu_Min25 { get; set; }
        public string Edu_Max25 { get; set; }
        public string Edu_Surrender_Strength1 { get; set; }
        public string Edu_Ultimate_Strength1 { get; set; }
        public string Edu_Relative_Strength1 { get; set; }
        public string Edu_Impact_Strength1 { get; set; }
        public string Edu_Hardship { get; set; }
        public string Edu_Property { get; set; }

        public string Edu_Surrender_Strength2 { get; set; }
        public string Edu_Ultimate_Strength2 { get; set; }
        public string Edu_Relative_Strength2 { get; set; }
        public string Edu_Impact_Strength2 { get; set; }

        public string Edu_FilePath1 { get; set; }
        public string Edu_FilePath2 { get; set; }
        public string Edu_FileName1 { get; set; }
        public string Edu_FileName2 { get; set; }

        public IFormFile Edu_File1 { get; set; }
        public IFormFile Edu_File2 { get; set; }

        public int? Edu_Product_Type_Id_Fk { get; set; }
        public int? Edu_Product_Material_Id_Fk { get; set; }
        public int? Edu_Din { get; set; }

        public int? Edu_Master { get; set; }
    }
    public class vwCardexPartViewModel

    {
        [Key]

        public string code { get; set; }
        public string Name { get; set; }
        public string Quantity1 { get; set; }
        public string Quantity2 { get; set; }


    }
    public class Kala_CodesViewModel


    {
        [Key]
        public long Kala_code_ID { get; set; }
        public string Kala_code_Code { get; set; }
        public int Kala_code_Kala_ID_Fk { get; set; }
        public string Main_Kala_Name { get; set; }
        public List<Kala_Codes> AllCodes { get; set; }
        public string Kala_Name { get; set; }

    }


    public class Customers_List_ViewModel

    {
        [Key]
        public long PartyID { get; set; }
        [Display(Name = "نام مشتری ")]
        public string FullName { get; set; }
        [Display(Name = "نام شرکت")]

        public string CompanyName { get; set; }
        [Display(Name = "کد ملی")]
        public string NationalID { get; set; }
        [Display(Name = "کد اقتصادی")]
        public string EconomicCode { get; set; }
        [Display(Name = "موبایل")]
        public string Mobile { get; set; }
        [Display(Name = "شماره مشتری")]
        public int Number { get; set; }
        [Display(Name = "تعداد  فاکتور")]
        public int sumnumber { get; set; }
        [Display(Name = "تعداد پیش فاکتور")]
        public int sumnumber2 { get; set; }
        [Display(Name = "مبلغ فاکتور")]
        public string sumnetprice { get; set; }
        [Display(Name = "مبلغ پیش فاکتور")]
        public string sumnetprice2 { get; set; }

        [Display(Name = "مبلغ فاکتور_")]
        public decimal sumnetprice_N { get; set; }
        [Display(Name = "مبلغ پیش فاکتور_")]
        public decimal sumnetprice2_N { get; set; }



        [Display(Name = "تاریخ ایجاد مشتری")]
        public DateTime? DeclarationDate { get; set; }
        public DateTime? LastModificationDate { get; set; }

        public long SumQuatation_Ok { get; set; }
        [Display(Name = " تعداد پیش فاکتور باطل شده")]
        public long SumQuatation_Not_Ok { get; set; }
        public long SumInvoice_Ok { get; set; }
        public long SumInvoice_Not_Ok { get; set; }

        public decimal MySum { get; set; }
        //public decimal MySum2  { get; set; }
        //public decimal MySumNotOk { get; set; } 
        public int SearchState { get; set; }
        [Display(Name = " تعداد فاکتور")]
        public int sumnumber_invoice { get; set; } = 0;
        [Display(Name = " تعداد کل پیش فاکتورها")]
        public int sumnumber_all_pishfactor { get; set; } = 0;
        [Display(Name = " تعداد پیش فاکتور باطل شده")]
        public int sumnumber_bateli_pishfactor { get; set; } = 0;
        [Display(Name = " تعداد پیش فاکتور بسته شده")]
        public int sumnumber_basteh_pishfactor { get; set; } = 0;
        [Display(Name = " تعداد پیش فاکتور در حال استفاده")]
        public int sumnumber_inuse_pishfactor { get; set; } = 0;
        [Display(Name = " تعداد پیش فاکتور ثبت شده")]
        public int sumnumber_sabt_pishfactor { get; set; } = 0;
        [Display(Name = " تعداد پیش فاکتور تایید شده")]
        public int sumnumber_taeed_pishfactor { get; set; } = 0;
        [Display(Name = " جمع کل فاکتورها")]
        public decimal sumnetprice_invoice { get; set; } = 0;
        [Display(Name = " جمع کل پیش فاکتورها")]
        public decimal sumnetprice_all_pishfactor { get; set; } = 0;
        public decimal sumnetprice_bateli_pishfactor { get; set; } = 0;
        public decimal sumnetprice_sabt_pishfactor { get; set; } = 0;
        public decimal sumnetprice_basteh_pishfactor { get; set; } = 0;
        public decimal sumnetprice_inuse_pishfactor { get; set; } = 0;
        public decimal sumnetprice_taeed_pishfactor { get; set; } = 0;

        public string S_sumnetprice_invoice { get; set; } = "0";
        public string S_sumnetprice_all_pishfactor { get; set; } = "0";
        public string S_sumnetprice_bateli_pishfactor { get; set; } = "0";
        public string S_sumnetprice_sabt_pishfactor { get; set; } = "0";
        public string S_sumnetprice_basteh_pishfactor { get; set; } = "0";
        public string S_sumnetprice_inuse_pishfactor { get; set; } = "0";
        public string S_sumnetprice_taeed_pishfactor { get; set; } = "0";
    }




    public class Kala_CodesViewModel2

    {
        [Key]
        public int Kala_code_ID { get; set; }
        public string Kala_code_Code { get; set; }
        public int Kala_code_Kala_ID_Fk { get; set; }
        [Display(Name = "نام کالا")]
        public string Main_Kala_Name { get; set; }
        public List<Kala_Codes> AllCodes { get; set; }

        public string Qty1 { get; set; }
        public string Qty4 { get; set; } 
        public string stock_name { get; set; }
        public string Qty2 { get; set; }

        public string Qty3 { get; set; }
        public string stock_name2 { get; set; }
        public string stock_name3 { get; set; }
        public string stock_name4 { get; set; } 

        [Display(Name = "کد کالا در انبار")]
        public string stock_code { get; set; }
        public string P_unit1 { get; set; }
        public string P_unit2 { get; set; }
        public string P_unit3 { get; set; }
        public string P_unit4 { get; set; } 

        public int Kala_quantity { get; set; }
        [Display(Name = "نام کالا")]
        public string Kala_Name { get; set; }

    }

    public class Kala_CodesViewModel3


    {
        [Key]
        public long PartID { get; set; }
        [Display(Name = "کد انبار")]
        public string Code { get; set; }
        [Display(Name = "نام کالا")]
        public string Part_Name { get; set; }
        [Display(Name = "وضعیت کالا")]
        public int State { get; set; }

        public int KalaIdLocal { get; set; }

        public string KalaIUserId { get; set; }

        public int? SelectedKala { get; set; }
        public string TR_User_Full_Name { get; set; }

        public string TR_Kala_Code { get; set; }
    }

    public class Temp_RequestViewModel


    {
        [Key]
        public int TR_id { get; set; }
        public int TR_Kala_Id_Local { get; set; }
        public int TR_Kala_Id_Rahkaran { get; set; }
        public string TR_Kala_Code { get; set; }
        public string TR_Kala_Name { get; set; }
        public string TR_User_Id_Fk { get; set; }
        public DateTime TR_Date { get; set; }
        public string TR_User_Full_Name { get; set; }

    }

    public class Temp_Customer_ContactViewModel


    {
        [Key]
        public int TR_id { get; set; }
        public int TR_Kala_Id_Local { get; set; }
        public int TR_Kala_Id_Rahkaran { get; set; }
        public string TR_Kala_Code { get; set; }
        public string TR_Kala_Name { get; set; }
        public string TR_User_Id_Fk { get; set; }
        public DateTime TR_Date { get; set; }
        public string TR_User_Full_Name { get; set; }

    }

    public class Kala_SelectedFinalViewModel

    {
        public List<Temp_Request> AllFinalSelect { get; set; }


    }



    public class Products_PriceViewModel
    {
        [Key]
        public int Prd_Id { get; set; }
        public string Prd_Name { get; set; }
        public DateTime? Prd_Date { get; set; }
        public string Prd_Type { get; set; }
        public string Prd_Size { get; set; }
        public string Prd_Thickness { get; set; }
        public string Prd_Dimensions { get; set; }
        public string Prd_Manufacturer { get; set; }
        public string Prd_Grade { get; set; }
        public string Prd_Alloy { get; set; }
        public string Prd_Standard { get; set; }
        public string Prd_Surface { get; set; }
        public string Prd_Status { get; set; }
        public string Prd_Length { get; set; }
        public string Prd_Height { get; set; }
        public string Prd_External_Internal_Diameter { get; set; }
        public string Prd_Unit { get; set; }
        public string Prd_Delivery_Place { get; set; }
        public double Prd_Price { get; set; }
        public string Prd_Price_Str { get; set; }
        //public string Prd_Last_Insert { get; set; }

        public string Prd_User_Id_Fk { get; set; }
        //public int? Prd_Master_Id_Fk { get; set; }
    }


    public class Temp_Fast_Qutation_Header_ViewModel
    {
        //[Key]
        public List<Temp_Fast_Qutation_Detail> AllDetail { get; set; }
        public int FQH_Id { get; set; }

        public int FQH_Number { get; set; }
        public string FQH_Customer_Name { get; set; }
        public string FQH_Customer_No { get; set; }
        public string FQH_Phone { get; set; }
        public string FQH_Mobile { get; set; }
        public DateTime? FQH_Create_Date { get; set; }
        public int? FQH_Oficial { get; set; }
        public DateTime? FQH_SendToCustomer_Date { get; set; }
        public DateTime? FQH_CustomerAnswer_Date { get; set; }
        public int? FQH_Final_Status { get; set; }
        public long? FQH_Total_Price { get; set; }
        public long? FQH_Tax { get; set; }
        public long? FQH_Discount { get; set; }
        public long? FQH_Additions { get; set; }
        public string FQH_User_Id_Fk { get; set; }
        public string FQH_Desc { get; set; }
        public string User_FullName { get; set; }
        public long FQH_Number_Rah { get; set; }
        public string FQH_How_Pay { get; set; }
        public int? FQH_Tax_Status { get; set; }
        public int? FQH_Deleted { get; set; }
        public string UserRole { get; set; }
        public string Price_Text { get; set; }
        public string Total_Price_Text { get; set; }

        public string User_FullName2 { get; set; }
        public IFormFile Qutation_File_Invoice { get; set; }
        public string FQH_File_Name { get; set; }

        public int? FQH_Type { get; set; }

        public int? FQH_SMS_Sent { get; set; }
        public string User_FullName3 { get; set; }
        public string User_FullName4 { get; set; }
        public string FQH_Massage_Recived_Code { get; set; }
        public string FQH_Massage_Recived_Date { get; set; }
        public long? Tatal_price_Header { get; set; } = 0;

        public string FQH_User_QC { get; set; }
        public string FQH_User_QC_Desc { get; set; }
        public string FQH_Customer_Status { get; set; }
        public string FQH_Customer_Comment { get; set; }
        //public long BasePrice { get; set; }
        
    }
    public class Qutation_Header_Detail_ViewModel
    {
        //[Key]

        public List<Temp_Fast_Qutation_Header> AllHeader { get; set; }
        public List<Temp_Fast_Qutation_Header_Query_Popup> AllHeader_Query_Popup { get; set; }
        public List<Temp_Fast_Qutation_Detail> AllDetail { get; set; }
        public List<Temp_Fast_Qutation_Detail_Query_Request> AllDetail_Query_Request { get; set; }

        public List<Temp_Fast_Qutation_Header_Query> AllFullHeader { get; set; }

        //جهت نمایش اقلام پیش فاکتورها در فرم صدور پیش فاکتور
        public List<Temp_Fast_Qutation_Detail_Show_Query> AllDetailShow { get; set; }
    }

    public class Qutation_Header_Rate_ViewModel
    {
        //[Key]

        public List<Temp_Fast_Qutation_Header> AllHeader { get; set; }
        public List<Temp_Fast_Qutation_Header> AllHeader_Manager { get; set; }
        public List<Temp_Fast_Qutation_Header_Query_Rate> AllHeader_Query_Rate { get; set; }
        public List<Temp_Fast_Qutation_Header_Query_Rate2> AllHeader_Query_Rate2 { get; set; }
        public List<Temp_Fast_Qutation_Header_Query_Rate_Manager> AllHeader_Query_Rate_Manager { get; set; }
        public List<Temp_Fast_Qutation_Detail> AllDetail { get; set; }
        public List<Temp_Fast_Qutation_Detail_Query_Request> AllDetail_Query_Request { get; set; }
        public string test { get; set; }
        //public string FQH_User_Rate { get; set; }
        //public double? User_rate { get; set; }
    }



    public class Temp_Fast_Qutation_Header_Query_Rate_ViewModel
    {
        [Key]

        public string User_Sales_name { get; set; }
        public int Sum_All { get; set; }
        public int Sum_Ok { get; set; }
        public int Sum_Open { get; set; }
        public int Sum_Faild { get; set; }
        public string Str_User_Rate { get; set; }
        public double? User_rate { get; set; }


    }



    public class Temp_Fast_Qutation_Detail_ViewModel
    {
        [Key]
        public int FQD_Id { get; set; }
        public int FQD_Header_Id_Fk { get; set; }
        public string FQD_Product_Name { get; set; }
        public string FQD_Product_Code { get; set; }
        public double? FQD_Product_Amont { get; set; }
        public string FQD_Product_Unit { get; set; }
        public long? FQD_Product_Price { get; set; }
        public long? FQD_Total_Price { get; set; }
        public string FQD_User_Id { get; set; }
        public string FQD_How_Pay { get; set; }
        public string FQD_Free_Qutation_Number { get; set; }
        public string FQD_Desc { get; set; }


    }
    public class Fast_Qutation_Header_ViewModel
    {

        [Key]
        public int FQH_Id { get; set; }
        public int? FQH_Number { get; set; }
        public string FQH_Customer_Name { get; set; }
        public string FQH_Customer_No { get; set; }
        public string FQH_Phone { get; set; }
        public string FQH_Mobile { get; set; }
        public DateTime? FQH_Create_Date { get; set; }
        public int? FQH_Oficial { get; set; }
        public DateTime? FQH_SendToCustomer_Date { get; set; }
        public DateTime? FQH_CustomerAnswer_Date { get; set; }
        public int? FQH_Final_Status { get; set; }
        public long? FQH_Total_Price { get; set; }
        public long? FQH_Tax { get; set; }
        public long? FQH_Discount { get; set; }
        public long? FQH_Additions { get; set; }
        public string FQH_User_Id_Fk { get; set; }
        public string FQH_Desc { get; set; }
    }

    public class Fast_Qutation_Detail_ViewModel
    {
        [Key]
        public int FQD_Id { get; set; }
        public int FQD_Header_Id_Fk { get; set; }
        public string FQD_Product_Name { get; set; }
        public string FQD_Product_Code { get; set; }
        public double? FQD_Product_Amont { get; set; }
        public string FQD_Product_Unit { get; set; }
        public long FQD_Product_Price { get; set; }
        public long? FQD_Total_Price { get; set; }
        public string FQD_User_Id { get; set; }
        public string FQD_How_Pay { get; set; }
        public string FQD_Free_Qutation_Number { get; set; }
        public string FQD_Desc { get; set; }


    }


    public class Qutation_Status_History_ViewModel
    {

        [Key]
        public long QSH_Id { get; set; }
        public long QSH_Qutatin_Header_Id_Fk { get; set; }
        public DateTime? QSH_Date { get; set; }
        public string QSH_User_Id_Fk { get; set; }
        public int QSH_Status { get; set; }
        public string QSH_Desc { get; set; }
        public int QSH_Disapproval_Id { get; set; }
        public int QSH_Cancel_Id { get; set; }
        public long QSH_Qutation_History_Id_Fk { get; set; }


    }

    public class Qutation_Status_History_List
    {
        //[Key]

        public List<Qutation_Status_History_Query> AllHeaderQutation_Status_History_Query { get; set; }
        //public List<Temp_Fast_Qutation_Detail> AllDetail { get; set; }
    }

    public class Debits_Fisrst_For_List_Of_Detail
    {
        //[Key]

        public List<ReadAllCustomerDebits> Fisrst_For_List_Of_Detail { get; set; }
        //public List<Temp_Fast_Qutation_Detail> AllDetail { get; set; }
    }

    public class Debits_List_Of_Order
    {
        //[Key]

        public List<ReadAllCustomerOrders> Fisrst_For_List_Of_Orders { get; set; }
        //public List<Temp_Fast_Qutation_Detail> AllDetail { get; set; }
    }
    public class Cheque_Fisrst_For_List_Of_Detail
    {
        //[Key]

        public List<ReadAllCustomerCheque> Fisrst_For_List_Of_Detail_Cheque { get; set; }
        //public List<Temp_Fast_Qutation_Detail> AllDetail { get; set; }
    }


    public class Price_Customer_Debits_History_ViewModel_List
    {
        //[Key]

        public List<Price_Customer_Debits_History> List_Of_Down_History { get; set; }
        //public List<Temp_Fast_Qutation_Detail> AllDetail { get; set; }
    }
    public class Price_Customer_Cheque_History_ViewModel_List
    {
        //[Key]

        public List<Price_Customer_Cheque_History> List_Of_Down_History { get; set; }
        //public List<Temp_Fast_Qutation_Detail> AllDetail { get; set; }
    }

    public class Quality_Control_History_List_ViewModel
    {
        //[Key]

        public List<Quality_Control_History> List_Of_Down_Quality { get; set; }
        //public List<Temp_Fast_Qutation_Detail> AllDetail { get; set; }
        public IFormFile QC_File_Image { get; set; }
        public string QutHis_Image_File_Link { get; set; }
        public int QC_Id { get; set; }
    }

    public class Price_Customer_Debits_History_ViewModel
    {
        [Key]
        public int Debit_Id { get; set; }
        public int Debit_rah_customer_id_Fk { get; set; }
        public int Debit_rah_customer_number { get; set; }
        public string Debit_user_id_fk { get; set; }
        public DateTime Debit_remined_customer_date { get; set; }
        public int Debit_status { get; set; }
        public string Debit_desc { get; set; }
        public DateTime Debit_next_customer_remined_date { get; set; }
        public int Debit_customer_call_type { get; set; }
        public string Debit_User_FullName { get; set; }

    }

    public class Price_Customer_Debits_History_ViewModel2
    {
        [Key]
        public int Debit_Id { get; set; }
        public int Debit_rah_customer_id_Fk { get; set; }
        public int Debit_rah_customer_number { get; set; }
        public string Debit_user_id_fk { get; set; }
        public DateTime Debit_remined_customer_date { get; set; }
        public int Debit_status { get; set; }
        public string Debit_desc { get; set; }
        public DateTime Debit_next_customer_remined_date { get; set; }
        public int Debit_customer_call_type { get; set; }
        public string User_FullName { get; set; }
    }
    public class ReadAllCustomerDebits_ViewModel
    {
        [Key]
        public long Cus_Debit_id { get; set; }
        public string Cus_Debit_Invoice_No { get; set; }
        public string Cus_Debit_Date { get; set; }
        public string Cus_Debit_Balanced_Date { get; set; }
        public string Cus_Debit_Customer_No { get; set; }
        public string Cus_Debit_Customer_Name { get; set; }
        public string Cus_Debit_User_Seller_Name { get; set; }
        public decimal? Cus_Debit_Customer_Debit { get; set; }
        public decimal Cus_Debit_User_Seller_Debit { get; set; }
        public decimal Cus_Debit_All_Debit { get; set; }
        public int? Cus_Debit_Level { get; set; }
        public decimal Cus_Debit_Not_Paied { get; set; }
        public int Cus_Debit_Days_Delay { get; set; }



    }



    public class ReadAllCustomerDebits_ViewModel2
    {

        //public string Invoice_No { get; set; }
        //public string Customer_Name { get; set; }  
        [Key]
        public long Cus_Debit_id { get; set; }
        public string Cus_Debit_Invoice_No { get; set; }
        public DateTime? Cus_Debit_Date { get; set; }
        public DateTime? Cus_Debit_Balanced_Date { get; set; }
        public string Cus_Debit_Customer_No { get; set; }
        public string Cus_Debit_Customer_Name { get; set; }
        public string Cus_Debit_User_Seller_Name { get; set; }
        public decimal? Cus_Debit_Customer_Debit { get; set; }
        public decimal Cus_Debit_User_Seller_Debit { get; set; }
        public decimal Cus_Debit_All_Debit { get; set; }
        public string Cus_Debit_Level { get; set; }
        public decimal Cus_Debit_Not_Paied { get; set; }
        public string Cus_Debit_Not_Paied_string { get; set; }
        public int Cus_Debit_Days_Delay { get; set; }
        public int Cus_Delaid_Date { get; set; }
        public decimal Cus_Remaind_Price { get; set; }

        public decimal Cus_Debits { get; set; }
        public string Cus_Tafsili_Code { get; set; }
    }

    public class ReadAllDebit_First_ViewModel
    {

        [Key]
        public long Cus_id { get; set; }
        public string Cus_Code { get; set; }
        public string Cus_Moien_Tilte { get; set; }
        public string Cus_Name { get; set; }
        [Display(Name = "معوقات")]
        public decimal? Cus_All_Debits { get; set; }
        [Display(Name = "مطالبات کلی")]
        public decimal? Cus_All_Total_Debits { get; set; }


        public decimal? Cus_All_Total_Debits_Last_Years { get; set; }
        public int? Cus_DebitStatus { get; set; }
        public DateTime? Cus_remined_customer_date { get; set; }


        public string Cus_Tel { get; set; }
        public string Seller_Name { get; set; }
        public string Seller_Code { get; set; }
        public string Supervisor_Name { get; set; }
    }

    public class ReadAllCheck_Return_List_ViewModel
    {

        //[Key]
        //public long Check_id { get; set; } 


        [Key]
        public long Check_Cus_id { get; set; }
        //public string Cus_Code { get; set; }
        public string Cus_Moien_Tilte { get; set; }
        //public string Cus_Name { get; set; }
        public string Check_Customer_Code { get; set; }
        public string Check_Customer_Name { get; set; }
        public long Check_Account_No { get; set; }
        public string Check_Number { get; set; }
        [Display(Name = "مبلغ چک واخواستی")]
        public decimal Check_Price { get; set; }
        [Display(Name = "تاریخ سررسید چک")]

        public DateTime? Check_Date { get; set; }
        public int? Check_ChequeStatus { get; set; }
        public DateTime? Check_remined_customer_date { get; set; }
        public string Broker_FullName { get; set; }
        public string Supervisor_FullName { get; set; }
        public DateTime? customer_Requested_date { get; set; }
        public int numofid { get; set; }

    }
    public class ReadAllQualityControl_ViewModel
    {
        [Key]
        public long Qlty_Id { get; set; }
        public long Qlty_Item_Id { get; set; }

        public string Qlty_No { get; set; }
        public DateTime? Qlty_Date { get; set; }
        public string Qlty_Status { get; set; }
        public string Qlty_Provider { get; set; }
        public string Qlty_Office { get; set; }


        public string Qlty_Buyer_Name { get; set; }
        public string Qlty_Quality_Expert_Name { get; set; }
        public string Qlty_Inspector_Name { get; set; }
        public int Qlty_Row_No { get; set; }
        public string Qlty_Product_Code { get; set; }
        public string Qlty_Product_Name { get; set; }
        public string Qlty_Unit_Name { get; set; }
        public decimal Qlty_Amount { get; set; }
        public decimal? Qlty_Fee { get; set; }
        public decimal Qlty_Price { get; set; }
        public string Qlty_Desc { get; set; }
        public string Qlty_Item_Status { get; set; }

        public int? Qlty_QualityStatus { get; set; }
        public DateTime? Qlty_Quality_Down_date { get; set; }
        public int? QutHis_Id { get; set; }


    }

    public class DailyPriceActivity_ViewModel
    {


        public string Title { get; set; }
        public string Summary { get; set; }
        public string User_Full_Name_Create { get; set; }
        public string PublishDate { get; set; }
        public string PublishDate2 { get; set; }


    }

    public class Activity_Monitoring_qotation_request_ViewModel
    {


        public string FName { get; set; }
        public string LName { get; set; }
        public int Count_Qutation { get; set; }
        public int Count_Qutation_Except_Request { get; set; }
        public int Count_Request { get; set; }
        public int Total { get; set; }



    }


    public class Temp_Fast_Qutation_Detail_Query_Report_Monitoring_ViewModel
    {


        public long QSH_Qutatin_Header_Id_Fk { get; set; }
        //public DateTime? QSH_Date { get; set; }
        public string QSH_Date_St { get; set; }
        public string QSH_Date_St_Hour { get; set; }

        public string UserFullName { get; set; }

        public long FQH_Number_Rah { get; set; }
        //public string LastName { get; set; }
        public string QS_Title { get; set; }
        public string QS_Tax_Type { get; set; }
        public string FQH_Customer_Name { get; set; }
        public string FQH_Tax_Status { get; set; }
        public string SaleUserFullName { get; set; }
        public string FQH_How_Pay { get; set; }

    }




    // TS ==============================================================================


    public class E_JobApplicantHistoryViewModel
    {
        [Key]
        public int PrH_Id { get; set; }
        public int Pr_ID { get; set; }
        public DateTime? Pr_PublishDate { get; set; }


        public string Pr_comment { get; set; }


    }
    public class E_JobApplicantNewViewModel
    {
        [Key]
        public int Pr_ID { get; set; }
        public DateTime? Pr_PublishDate { get; set; }
        [Required(ErrorMessage = "وارد نمودن این فیلد الزامی است.")]
        public string Pr_National_code { get; set; }
        public string Pr_Save_Date { get; set; }
        public string Pr_Introducing { get; set; }
        [Required(ErrorMessage = "وارد نمودن این فیلد الزامی است.")]
        public string Pr_Part { get; set; }
        [Required(ErrorMessage = "وارد نمودن این فیلد الزامی است.")]
        public string Pr_Name { get; set; }
        [Required(ErrorMessage = "وارد نمودن این فیلد الزامی است.")]
        public string Pr_LastName { get; set; }
        [Required(ErrorMessage = "وارد نمودن این فیلد الزامی است.")]
        public string Pr_FatherName { get; set; }
        public string Pr_Religion { get; set; }
        public string Pr_Birth_Place { get; set; }
        [Required(ErrorMessage = "وارد نمودن این فیلد الزامی است.")]
        public string Pr_Birth_Year { get; set; }
        [Required(ErrorMessage = "وارد نمودن این فیلد الزامی است.")]
        public string Pr_Certificate_No { get; set; }
        public string Pr_Religion2 { get; set; }
        public string Pr_Education_Level { get; set; }
        public string Pr_Corrected { get; set; }
        public string Pr_Education_Locate { get; set; }
        public string Pr_Privious_Job { get; set; }
        public string Pr_Privious_Job_Address { get; set; }
        public string Pr_privious_Job_Tel { get; set; }
        public string Pr_Privious_Job_Manager { get; set; }
        public string Pr_Privious_Job_Date { get; set; }
        public string Pr_Privious_Job_Seperate_Reason { get; set; }
        public string Pr_Work_Job_Exprience { get; set; }
        [Required(ErrorMessage = "وارد نمودن این فیلد الزامی است.")]
        public string Pr_Privious_Job_Salary { get; set; }
        [Required(ErrorMessage = "وارد نمودن این فیلد الزامی است.")]
        public string Pr_Request_Salary { get; set; }
        [Required(ErrorMessage = "وارد نمودن این فیلد الزامی است.")]
        public string Pr_Marital_Status { get; set; }
        public string Pr_Family_Count { get; set; }
        public string Pr_Child_Count { get; set; }
        public string Pr_Girl_Count { get; set; }
        public string Pr_Boy_Count { get; set; }
        public string Pr_Wife_Job { get; set; }
        public string Pr_Father_Job { get; set; }
        public string Pr_Mother_Job { get; set; }
        public string Pr_Qusetion_Home { get; set; }
        public string Pr_Qusetion_Car { get; set; }
        public string Pr_Qusetion_Cart { get; set; }
        public string Pr_Qusetion_Warranty { get; set; }
        public string Pr_Qusetion_Garantor { get; set; }
        public string Pr_Garantor_Address { get; set; }
        public string Pr_Qusetion_Finacial { get; set; }
        public string Pr_Question_SSO { get; set; }
        public string Pr_Question_ICT { get; set; }
        public string Pr_Question_English { get; set; }
        [Required(ErrorMessage = "وارد نمودن این فیلد الزامی است.")]
        public string Pr_Question_Iron { get; set; }
        [Required(ErrorMessage = "وارد نمودن این فیلد الزامی است.")]
        public string Pr_Question_Iron_Family { get; set; }
        [Required(ErrorMessage = "وارد نمودن این فیلد الزامی است.")]
        public string Pr_Question_Tobacco { get; set; }
        [Required(ErrorMessage = "وارد نمودن این فیلد الزامی است.")]
        public string Pr_Question_Bad_Background { get; set; }
        [Required(ErrorMessage = "وارد نمودن این فیلد الزامی است.")]
        public string Pr_Home_Address { get; set; }
        [Required(ErrorMessage = "وارد نمودن این فیلد الزامی است.")]
        public string Pr_Home_Tel { get; set; }
        [Required(ErrorMessage = "وارد نمودن این فیلد الزامی است.")]
        public string Pr_Mobile { get; set; }
        public string Pr_Job_Desc { get; set; }
        [Required(ErrorMessage = "وارد نمودن این فیلد الزامی است.")]
        public string Pr_Skill_Desc { get; set; }
        public string Pr_Extra_Desc { get; set; }
        public string Pr_Signature { get; set; }
        public string Pr_Master_Desc { get; set; }
        public string Pr_Master_IQ_Test { get; set; }
        public string Pr_Master_Character_Test { get; set; }
        public string Pr_Master_Addiction_Test { get; set; }
        public string Pr_Police_Clearance { get; set; }
        public float Pr_S1_Value { get; set; }
        public float Pr_S2_Value { get; set; }
        public float Pr_S3_Value { get; set; }
        public float Pr_S4_Value { get; set; }
        [Display(Name = "تست DISC")]
        public int Pr_Test_Down { get; set; }
        public int? Pr_In_Out_Status { get; set; }
        public float Pr_X1 { get; set; }
        public float Pr_X2 { get; set; }
        public float Pr_X3 { get; set; }
        public float Pr_X4 { get; set; }

        public string Pr_Sister { get; set; }
        public string Pr_Brother { get; set; }
        [Required(ErrorMessage = "وارد نمودن این فیلد الزامی است.")]
        public string Pr_Connect_Type { get; set; }
        public string Pr_Connector_Name { get; set; }
        public string Pr_Iron_Name { get; set; }
        [Required(ErrorMessage = "وارد نمودن این فیلد الزامی است.")]
        public string Pr_Last_Education { get; set; }
        public string Pr_Year_Education { get; set; }
        [Required(ErrorMessage = "وارد نمودن این فیلد الزامی است.")]
        public string Pr_Field_Education { get; set; }
        public string Pr_Average_Education { get; set; }
        public string Pr_Univercity { get; set; }
        public string Pr_Soldier_Place { get; set; }

        public string Pr_Soldier_Exempt { get; set; }
        public string Pr_Soldier_Exempt_Type { get; set; }
        [Required(ErrorMessage = "وارد نمودن این فیلد الزامی است.")]
        public string Pr_Alcoholic { get; set; }
        public string Pr_Why_Load_Background { get; set; }
        [Required(ErrorMessage = "وارد نمودن این فیلد الزامی است.")]
        public string Pr_Force_Tel { get; set; }
        public string Pr_Car_Type { get; set; }
        public string Pr_Work_With_SSO { get; set; }
        public string Pr_Work_No_SSO { get; set; }
        [Required(ErrorMessage = "وارد نمودن این فیلد الزامی است.")]
        public string Pr_Have_Job { get; set; }
        [Required(ErrorMessage = "وارد نمودن این فیلد الزامی است.")]
        public string Pr_Have_Job_History { get; set; }
        public string Pr_Td_Company1 { get; set; }
        public string Pr_Td_Company2 { get; set; }
        public string Pr_Td_Company3 { get; set; }
        public string Pr_Td_Company4 { get; set; }
        public string Pr_Td_Company5 { get; set; }
        public string Pr_Td_From_Year1 { get; set; }
        public string Pr_Td_From_Year2 { get; set; }
        public string Pr_Td_From_Year3 { get; set; }
        public string Pr_Td_From_Year4 { get; set; }
        public string Pr_Td_From_Year5 { get; set; }
        public string Pr_Td_To_Year1 { get; set; }
        public string Pr_Td_To_Year2 { get; set; }
        public string Pr_Td_To_Year3 { get; set; }
        public string Pr_Td_To_Year4 { get; set; }
        public string Pr_Td_To_Year5 { get; set; }
        public string Pr_Td_Position1 { get; set; }
        public string Pr_Td_Position2 { get; set; }
        public string Pr_Td_Position3 { get; set; }
        public string Pr_Td_Position4 { get; set; }
        public string Pr_Td_Position5 { get; set; }
        public string Pr_Td_Reason1 { get; set; }
        public string Pr_Td_Reason2 { get; set; }
        public string Pr_Td_Reason3 { get; set; }
        public string Pr_Td_Reason4 { get; set; }
        public string Pr_Td_Reason5 { get; set; }
        public string Pr_Td_Tel1 { get; set; }
        public string Pr_Td_Tel2 { get; set; }
        public string Pr_Td_Tel3 { get; set; }
        public string Pr_Td_Tel4 { get; set; }
        public string Pr_Td_Tel5 { get; set; }
        public string Pr_Td_Manager1 { get; set; }
        public string Pr_Td_Manager2 { get; set; }
        public string Pr_Td_Manager3 { get; set; }
        public string Pr_Td_Manager4 { get; set; }
        public string Pr_Td_Manager5 { get; set; }
        public string Pr_Td_Salary1 { get; set; }
        public string Pr_Td_Salary2 { get; set; }
        public string Pr_Td_Salary3 { get; set; }
        public string Pr_Td_Salary4 { get; set; }
        public string Pr_Td_Salary5 { get; set; }
        public string Pr_Test_Time { get; set; }
        public string Pr_All_Confimation { get; set; }
        [Required(ErrorMessage = "وارد نمودن این فیلد الزامی است.")]
        public string Pr_sex { get; set; }
        public string Pr_comment { get; set; }

        [Required(ErrorMessage = "وارد نمودن این فیلد الزامی است.")]
        public string Pr_Department_Id_Fk { get; set; }
        public string Pr_Previce_Id_Fk { get; set; }
        [Required(ErrorMessage = "وارد نمودن این فیلد الزامی است.")]
        public string Pr_Skills_Id_Fk { get; set; }

        public string Pr_Many_Skills_Ids { get; set; }

        public string Pr_Many_Skills_Names { get; set; }
        public string Pr_Image_File_Path { get; set; }
        //public int Current_App_Id { get; set; }
        public int? JAL_Level { get; set; }
        public int? Pr_Archived { get; set; }
        [Required(ErrorMessage = "وارد نمودن این فیلد الزامی است.")]
        public string Pr_Age { get; set; }
        public string Pr_Postcode { get; set; }
        [Required(ErrorMessage = "وارد نمودن این فیلد الزامی است.")]
        public string Pr_Have_Relation_In_Hamiran { get; set; }
        public string Pr_Relation_Name { get; set; }
        public string Pr_Have_Illness { get; set; }
        public string Pr_Illness_Desc { get; set; }
        [Required(ErrorMessage = "وارد نمودن این فیلد الزامی است.")]
        public int Pr_Branch_Id_Fk { get; set; }
        public string Branch_Name { get; set; }

        //public IFormFile App_File_Image { get; set; }
        //public string App_File_Name_Image { get; set; }

        public string Pr_Iron_Relation_Type { get; set; }

        public string Pr_Hamiran_Relation_Type { get; set; }
        public string JEDep_Title { get; set; }
        public string Sk_Title { get; set; }
        public string E_Branch_Title { get; set; }
        [Required(ErrorMessage = "وارد نمودن این فیلد الزامی است.")]
        public string Pr_Cooperation_Type { get; set; }
        public int Pr_Iq_Score { get; set; }
        public int Pr_Iq_Time { get; set; }
        public string Pr_MBTI_Score { get; set; }
    }

    public class E_Job_Applicant_Status_ViewModel


    {
        [Key]
        public int JAS_Id { get; set; }
        public int JAS_JobApplicant_Id_Fk { get; set; }
        public DateTime JAS_Date { get; set; }
        public int JAS_JobStatus_Id_Fk { get; set; }
        public string JAS_User_Id_Fk { get; set; }
        public int JAS_Level { get; set; }
        public string JAS_Desc { get; set; }
        public int? JAS_Last_Record { get; set; }
        public int? JAS_Level1_Status { get; set; }
        public int? JAS_Level2_Status { get; set; }
        public int? JAS_Level3_Status { get; set; }
        public int? JAS_Level4_Status { get; set; }
        public int? JAS_Level5_Status { get; set; }
        public int? JAS_Level6_Status { get; set; }
        public int? JAS_Level7_Status { get; set; }
        public int? JAS_Level8_Status { get; set; }
        public int? JAS_Level9_Status { get; set; }
        public int? JAS_Level10_Status { get; set; }


        public int? JAS_Level1_Result { get; set; }
        public int? JAS_Level2_Result { get; set; }
        public int? JAS_Level3_Result { get; set; }
        public int? JAS_Level4_Result { get; set; }
        public int? JAS_Level5_Result { get; set; }
        public int? JAS_Level6_Result { get; set; }
        public int? JAS_Level7_Result { get; set; }
        public int? JAS_Level8_Result { get; set; }
        public int? JAS_Level9_Result { get; set; }
        public int? JAS_Level10_Result { get; set; }
        public string JAS_Level1_Desc { get; set; }
        public string JAS_Level2_Desc { get; set; }
        public string JAS_Level3_Desc { get; set; }
        public string JAS_Level4_Desc { get; set; }
        public string JAS_Level5_Desc { get; set; }
        public string JAS_Level6_Desc { get; set; }
        public string JAS_Level7_Desc { get; set; }
        public string JAS_Level8_Desc { get; set; }
        public string JAS_Level9_Desc { get; set; }
        public string JAS_Level10_Desc { get; set; }
        public string JAS_Level1_User_Id_Fk { get; set; }
        public string JAS_Level2_User_Id_Fk { get; set; }
        public string JAS_Level3_User_Id_Fk { get; set; }
        public string JAS_Level4_User_Id_Fk { get; set; }
        public string JAS_Level5_User_Id_Fk { get; set; }
        public string JAS_Level6_User_Id_Fk { get; set; }
        public string JAS_Level7_User_Id_Fk { get; set; }
        public string JAS_Level8_User_Id_Fk { get; set; }
        public string JAS_Level9_User_Id_Fk { get; set; }
        public string JAS_Level10_User_Id_Fk { get; set; }

        public DateTime? JAS_Level1_Date { get; set; }
        public DateTime? JAS_Level2_Date { get; set; }
        public DateTime? JAS_Level3_Date { get; set; }
        public DateTime? JAS_Level4_Date { get; set; }
        public DateTime? JAS_Level5_Date { get; set; }
        public DateTime? JAS_Level6_Date { get; set; }
        public DateTime? JAS_Level7_Date { get; set; }
        public DateTime? JAS_Level8_Date { get; set; }
        public DateTime? JAS_Level9_Date { get; set; }
        public DateTime? JAS_Level10_Date { get; set; }

        public string JAS_First_Meet_Date { get; set; }
        public string JAS_Second_Meet_Date { get; set; }
        public string JAS_IQ_Score { get; set; }
        public string JAS_IQ_Time { get; set; }
        public string JAS_Emp_Properties1_Score { get; set; }
        public string JAS_Emp_Properties2_Score { get; set; }
        public string JAS_Emp_Properties3_Score { get; set; }
        public string JAS_Emp_Properties4_Score { get; set; }
        public string JAS_Emp_Properties5_Score { get; set; }
        public string JAS_Emp_Properties6_Score { get; set; }
        public string JAS_Emp_Properties7_Score { get; set; }
        public string JAS_Emp_Properties8_Score { get; set; }
        public string JAS_Emp_Properties9_Score { get; set; }
        public string JAS_Emp_Properties10_Score { get; set; }
        public string JAS_Emp_Properties11_Score { get; set; }
        public string JAS_Emp_Properties12_Score { get; set; }

        public string JAS_Last_Level_Changed { get; set; }
        public string JAS_Name { get; set; }
        public string JAS_LastName { get; set; }

        public int? JAS_Management_Department_Id_Fk { get; set; }
        public int? JAS_Cancel_reson_Id1_Fk { get; set; }
        public int? JAS_Cancel_reson_Id2_Fk { get; set; }
        public int? JAS_Cancel_reson_Id3_Fk { get; set; }
        public int? JAS_Cancel_reson_Id4_Fk { get; set; }
        public int? JAS_Cancel_reson_Id5_Fk { get; set; }
        public int? JAS_Cancel_reson_Id6_Fk { get; set; }
        public int? JAS_Cancel_reson_Id7_Fk { get; set; }
        public int? JAS_Cancel_reson_Id8_Fk { get; set; }
        public int? JAS_Cancel_reson_Id9_Fk { get; set; }
        public int? JAS_Cancel_reson_Id10_Fk { get; set; }
    }


    public class E_Job_Applicant_Status_ViewModel2


    {
        [Key]
        public int JAS_Id { get; set; }
        public int JAS_JobApplicant_Id_Fk { get; set; }
        public DateTime JAS_Date { get; set; }
        public int JAS_JobStatus_Id_Fk { get; set; }
        public string JAS_User_Id_Fk { get; set; }
        public int JAS_Level { get; set; }
        public string JAS_Desc { get; set; }
        public int? JAS_Last_Record { get; set; }
        public int? JAS_Level1_Status { get; set; }
        public int? JAS_Level2_Status { get; set; }
        public int? JAS_Level3_Status { get; set; }
        public int? JAS_Level4_Status { get; set; }
        public int? JAS_Level5_Status { get; set; }
        public int? JAS_Level6_Status { get; set; }
        public int? JAS_Level7_Status { get; set; }
        public int? JAS_Level8_Status { get; set; }
        public int? JAS_Level9_Status { get; set; }
        public int? JAS_Level10_Status { get; set; }


        public int? JAS_Level1_Result { get; set; }
        public int? JAS_Level2_Result { get; set; }
        public int? JAS_Level3_Result { get; set; }
        public int? JAS_Level4_Result { get; set; }
        public int? JAS_Level5_Result { get; set; }
        public int? JAS_Level6_Result { get; set; }
        public int? JAS_Level7_Result { get; set; }
        public int? JAS_Level8_Result { get; set; }
        public int? JAS_Level9_Result { get; set; }
        public int? JAS_Level10_Result { get; set; }
        public string JAS_Level1_Desc { get; set; }
        public string JAS_Level2_Desc { get; set; }
        public string JAS_Level3_Desc { get; set; }
        public string JAS_Level4_Desc { get; set; }
        public string JAS_Level5_Desc { get; set; }
        public string JAS_Level6_Desc { get; set; }
        public string JAS_Level7_Desc { get; set; }
        public string JAS_Level8_Desc { get; set; }
        public string JAS_Level9_Desc { get; set; }
        public string JAS_Level10_Desc { get; set; }
        public string JAS_Level1_User_Id_Fk { get; set; }
        public string JAS_Level2_User_Id_Fk { get; set; }
        public string JAS_Level3_User_Id_Fk { get; set; }
        public string JAS_Level4_User_Id_Fk { get; set; }
        public string JAS_Level5_User_Id_Fk { get; set; }
        public string JAS_Level6_User_Id_Fk { get; set; }
        public string JAS_Level7_User_Id_Fk { get; set; }
        public string JAS_Level8_User_Id_Fk { get; set; }
        public string JAS_Level9_User_Id_Fk { get; set; }
        public string JAS_Level10_User_Id_Fk { get; set; }

        public DateTime? JAS_Level1_Date { get; set; }
        public DateTime? JAS_Level2_Date { get; set; }
        public DateTime? JAS_Level3_Date { get; set; }
        public DateTime? JAS_Level4_Date { get; set; }
        public DateTime? JAS_Level5_Date { get; set; }
        public DateTime? JAS_Level6_Date { get; set; }
        public DateTime? JAS_Level7_Date { get; set; }
        public DateTime? JAS_Level8_Date { get; set; }
        public DateTime? JAS_Level9_Date { get; set; }
        public DateTime? JAS_Level10_Date { get; set; }

        public string JAS_First_Meet_Date { get; set; }
        public string JAS_Second_Meet_Date { get; set; }
        public string JAS_IQ_Score { get; set; }
        public string JAS_IQ_Time { get; set; }
        public string JAS_Emp_Properties1_Score { get; set; }
        public string JAS_Emp_Properties2_Score { get; set; }
        public string JAS_Emp_Properties3_Score { get; set; }
        public string JAS_Emp_Properties4_Score { get; set; }
        public string JAS_Emp_Properties5_Score { get; set; }
        public string JAS_Emp_Properties6_Score { get; set; }
        public string JAS_Emp_Properties7_Score { get; set; }
        public string JAS_Emp_Properties8_Score { get; set; }
        public string JAS_Emp_Properties9_Score { get; set; }
        public string JAS_Emp_Properties10_Score { get; set; }
        public string JAS_Emp_Properties11_Score { get; set; }
        public string JAS_Emp_Properties12_Score { get; set; }
        public string JAS_Last_Level_Changed { get; set; }

        public string JAS_Full_Name { get; set; }

    }
    public class E_Personel_Movment_ViewModel

    {
        [Key]
        public int PMov_Id { get; set; }
        public int PMov_App_Id_Fk { get; set; }

        public string PMov_Next_Date1_Persian1 { get; set; }
        public string PMov_Next_Date2_Persian2 { get; set; }
        public string PMov_Next_Date3_Persian3 { get; set; }


        public string PMov_User_Id_Fk { get; set; }

        public DateTime? PMov_Date { get; set; }
        public string PMov_Cur_Dep_Name { get; set; }
        public string PMov_Cur_Dep_Manager { get; set; }
        public string PMov_Cur_Post { get; set; }
        public DateTime? PMov_Next_Date1 { get; set; }
        public string PMov_Next_Dep_Name1 { get; set; }
        public string PMov_Next_Dep_Manager1 { get; set; }
        public string PMov_Next_Dep_Post1 { get; set; }
        public string PMov_Next_Dep_Desc1 { get; set; }
        public DateTime? PMov_Next_Date2 { get; set; }
        public string PMov_Next_Dep_Name2 { get; set; }
        public string PMov_Next_Dep_Manager2 { get; set; }
        public string PMov_Next_Dep_Post2 { get; set; }
        public string PMov_Next_Dep_Desc2 { get; set; }
        public DateTime? PMov_Next_Date3 { get; set; }
        public string PMov_Next_Dep_Name3 { get; set; }
        public string PMov_Next_Dep_Manager3 { get; set; }
        public string PMov_Next_Dep_Post3 { get; set; }
        public string PMov_Next_Dep_Desc3 { get; set; }

        public DateTime? PMov_Exit_Date1 { get; set; }
        public DateTime? PMov_Exit_Date2 { get; set; }
        public DateTime? PMov_Exit_Date3 { get; set; }

        public string PMov_Exit_Date1_Persian1 { get; set; }
        public string PMov_Exit_Date2_Persian2 { get; set; }
        public string PMov_Exit_Date3_Persian3 { get; set; }
    }

    public class E_Personel_Traning_ViewModel

    {
        [Key]
        public int PTra_Id { get; set; }
        public int PTra_App_Id_Fk { get; set; }
        public string PTra_User_Id_Fk { get; set; }

        public string PTra_Title1 { get; set; }
        public string PTra_Score1 { get; set; }
        public string PTra_Title2 { get; set; }
        public string PTra_Score2 { get; set; }
        public string PTra_Title3 { get; set; }
        public string PTra_Score3 { get; set; }
        public string PTra_Title4 { get; set; }
        public string PTra_Score4 { get; set; }
        public string PTra_Title5 { get; set; }
        public string PTra_Score5 { get; set; }
        public string PTra_Title6 { get; set; }
        public string PTra_Score6 { get; set; }
        public string PTra_Title7 { get; set; }
        public string PTra_Score7 { get; set; }
        public string PTra_Title8 { get; set; }
        public string PTra_Score8 { get; set; }
        public string PTra_Title9 { get; set; }
        public string PTra_Score9 { get; set; }
        public string PTra_Title10 { get; set; }
        public string PTra_Score10 { get; set; }
        //public string PTra_Title11 { get; set; }
        //public string PTra_Score11 { get; set; }
        //public string PTra_Title12 { get; set; }
        //public string PTra_Score12 { get; set; }
        public int PTra_Train_Id_Fk_1 { get; set; }
        public int PTra_Train_Id_Fk_2 { get; set; }
        public int PTra_Train_Id_Fk_3 { get; set; }
        public int PTra_Train_Id_Fk_4 { get; set; }
        public int PTra_Train_Id_Fk_5 { get; set; }
        public int PTra_Train_Id_Fk_6 { get; set; }
        public int PTra_Train_Id_Fk_7 { get; set; }
        public int PTra_Train_Id_Fk_8 { get; set; }
        public int PTra_Train_Id_Fk_9 { get; set; }
        public int PTra_Train_Id_Fk_10 { get; set; }



    }

    public class E_Personel_Assessment_ViewModel

    {
        [Key]
        public int PAses_Id { get; set; }
        public int PAses_App_Id_Fk { get; set; }

        public string PAses_Enter_Date_In_Company_Persian { get; set; }
        public string PAses_Enter_Date_In_Department_Persian { get; set; }
        public string PAses_From_Date_Persian { get; set; }
        public string PAses_To_Date_Persian { get; set; }


        public string PAses_User_Id_Fk { get; set; }
        public string PAses_Mangement_Name { get; set; }
        public string PAses_Department_Name { get; set; }

        public DateTime? PAses_Enter_Date_In_Company { get; set; }
        public DateTime? PAses_Enter_Date_In_Department { get; set; }
        public string PAses_Traning_Mangement_Name { get; set; }
        public DateTime? PAses_From_Date { get; set; }
        public DateTime? PAses_To_Date { get; set; }
        public string PAses_Week_No { get; set; }
        public string PAses_Title1 { get; set; }
        public string PAses_Title2 { get; set; }
        public string PAses_Title3 { get; set; }
        public string PAses_Title4 { get; set; }
        public string PAses_Title5 { get; set; }
        public string PAses_Title6 { get; set; }
        public string PAses_Title7 { get; set; }
        public string PAses_Title8 { get; set; }
        public string PAses_Title9 { get; set; }
        public string PAses_Title10 { get; set; }
        public string PAses_Title11 { get; set; }
        public string PAses_Title12 { get; set; }
        public string PAses_Title13 { get; set; }
        public string PAses_Title14 { get; set; }

        public string PAses_Score1 { get; set; }
        public string PAses_Score2 { get; set; }
        public string PAses_Score3 { get; set; }
        public string PAses_Score4 { get; set; }
        public string PAses_Score5 { get; set; }
        public string PAses_Score6 { get; set; }
        public string PAses_Score7 { get; set; }
        public string PAses_Score8 { get; set; }
        public string PAses_Score9 { get; set; }
        public string PAses_Score10 { get; set; }
        public string PAses_Score11 { get; set; }
        public string PAses_Score12 { get; set; }
        public string PAses_Score13 { get; set; }
        public string PAses_Score14 { get; set; }

        public string PAses_Saturday_in { get; set; }
        public string PAses_Saturday_out { get; set; }
        public string PAses_Sunday_in { get; set; }
        public string PAses_Sunday_out { get; set; }
        public string PAses_Monday_in { get; set; }
        public string PAses_Monday_out { get; set; }
        public string PAses_Tuesday_in { get; set; }
        public string PAses_Tuesday_out { get; set; }
        public string PAses_Wensday_in { get; set; }
        public string PAses_Wensday_out { get; set; }
        public string PAses_Thursday_in { get; set; }
        public string PAses_Thursday_out { get; set; }
        public string PAses_Desc1 { get; set; }
        public string PAses_Desc2 { get; set; }
        public string PAses_Desc3 { get; set; }

        public string PAses_Total_Score { get; set; }
        public int? PAses_Status { get; set; }


    }

    //public class UserList
    //{
    //    [Display(Name = "کلمه عبور فعلی")]
    //    [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
    //    //[DataType(DataType.Password)]
    //    public string OldPassword { get; set; }

    //    [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
    //    [StringLength(100, ErrorMessage = "{0} باید دارای حداقل {2} کاراکتر و حداکثر دارای {1} کاراکتر باشد.", MinimumLength = 6)]
    //    //[DataType(DataType.Password)]
    //    [Display(Name = "کلمه عبور جدید")]
    //    public string NewPassword { get; set; }

    //    //[DataType(DataType.Password)]
    //    [Compare("NewPassword", ErrorMessage = "کلمه عبور وارد شده با تکرار کلمه عبور مطابقت ندارد.")]
    //    [Display(Name = "تکرار کلمه عبور جدید")]
    //    public string ConfirmPassword { get; set; }





    //    public string Id { get; set; }
    //    [Display(Name = "نام کاربری")]
    //    public string UserName { get; set; }
    //    public string NormalizedUserName { get; set; }
    //    public string Email { get; set; }
    //    public string NormalizedEmail { get; set; }
    //    public Boolean EmailConfirmed { get; set; }

    //    public string SecurityStamp { get; set; }
    //    public string ConcurrencyStamp { get; set; }
    //    public string PhoneNumber { get; set; }
    //    public Boolean PhoneNumberConfirmed { get; set; }
    //    public Boolean TwoFactorEnabled { get; set; }
    //    public DateTime? LockoutEnd { get; set; }
    //    public Boolean LockoutEnabled { get; set; }
    //    public int AccessFailedCount { get; set; }
    //    public DateTime? BirthDate { get; set; }
    //    [Display(Name = "نام")]
    //    public string FirstName { get; set; }
    //    [Display(Name = "نام خانوادگی")]
    //    public string LastName { get; set; }
    //    public string Image { get; set; }
    //    public Boolean IsActive { get; set; }
    //    public DateTime? LastVisitDateTime { get; set; }
    //    public DateTime RegisterDate { get; set; }
    //    [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
    //    [Display(Name = "نوع کاربر")]
    //    public string UserRole { get; set; }
    //}
    //============================================================================================
    //public class BooksCreateEditViewModel
    //{
    //    //public BooksCreateEditViewModel(BooksSubCategoriesViewModel _SubCategoriesVM)
    //    //{
    //    //    SubCategoriesVM = _SubCategoriesVM;
    //    //}

    //    //public BooksCreateEditViewModel()
    //    //{

    //    //}


    //    public int BookID { get; set; }

    //    public DateTime? PublishDate { get; set; }

    //    public BooksSubCategoriesViewModel SubCategoriesVM { get; set; }

    //    public IEnumerable<TreeViewCategory> Categories { get; set; }

    //    [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
    //    [Display(Name = "عنوان ")]
    //    public string Title { get; set; }

    //    public bool RecentIsPublish { get; set; }

    //    [Display(Name = "خلاصه")]
    //    public string Summary { get; set; }

    //    [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
    //    [Display(Name = "قیمت")]
    //    public int Price { get; set; }

    //    [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
    //    [Display(Name = "موجودی")]
    //    public int Stock { get; set; }
    //    public string File { get; set; }

    //    [Display(Name = "تعداد صفحات")]
    //    public int NumOfPages { get; set; }

    //    [Display(Name = "وزن")]
    //    public short Weight { get; set; }

    //    [Display(Name = "شابک")]
    //    public string ISBN { get; set; }

    //    [Display(Name = " این کتاب روی سایت منتشر شود.")]
    //    public bool IsPublish { get; set; }


    //    [Display(Name = "سال انتشار")]
    //    public int PublishYear { get; set; }

    //    [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
    //    [Display(Name = "زبان")]
    //    public int LanguageID { get; set; }

    //    [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
    //    [Display(Name = "ناشر")]
    //    public int PublisherID { get; set; }

    //    [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
    //    [Display(Name = "نویسندگان")]
    //    public int[] AuthorID { get; set; }

    //    [Display(Name = "مترجمان")]
    //    public int[] TranslatorID { get; set; }

    //    public int[] CategoryID { get; set; }
    //}

    //public class BooksSubCategoriesViewModel
    //{
    //    public BooksSubCategoriesViewModel(List<TreeViewCategory> _Categories, int[] _CategoryID)
    //    {
    //        Categories = _Categories;
    //        CategoryID = _CategoryID;
    //    }

    //    public List<TreeViewCategory> Categories { get; set; }
    //    public int[] CategoryID { get; set; }
    //}

    //public class AuthorList
    //{
    //    public int AuthorID { get; set; }
    //    public string NameFamily { get; set; }
    //}

    //public class TranslatorList
    //{
    //    public int TranslatorID { get; set; }
    //    public string NameFamily { get; set; }
    //}

    //public class BooksIndexViewModel
    //{
    //    public int BookID { get; set; }

    //    [Display(Name ="عنوان")]
    //    public string Title { get; set; }

    //    [Display(Name = "قیمت")]
    //    public int Price { get; set; }

    //    [Display(Name = "موجودی")]
    //    public int Stock { get; set; }

    //    [Display(Name = "شابک")]
    //    public string ISBN { get; set; }

    //    [Display(Name = "ناشر")]
    //    public string PublisherName { get; set; }

    //    [Display(Name = "تاریخ انتشار در سایت")]
    //    public DateTime? PublishDate { get; set; }

    //    [Display(Name = "وضعیت")]
    //    public bool? IsPublish { get; set; }

    //    [Display(Name = "نویسندگان")]
    //    public string Author { get; set; }

    //    [Display(Name = "مترجمان")]
    //    public string Translator { get; set; }

    //    [Display(Name = "دسته بندی ها")]
    //    public string Category { get; set; }
    //    public string Language { get; set; }
    //}


    //public class BooksAdvancedSearch
    //{
    //    public string Title { get; set; }
    //    public string ISBN { get; set; }
    //    public string Author { get; set; }
    //    public string Publisher { get; set; }
    //    public string Language { get; set; }
    //    public string Translator { get; set; }
    //    public string Category { get; set; }
    //}

    //public class ReadAllBook
    //{
    //    public int BookID { get; set; }
    //    public string Title { get; set; }
    //    public string Summary { get; set; }
    //    public int Price { get; set; }
    //    public int Stock { get; set; }
    //    public int NumOfPages { get; set; }
    //    public short Weight { get; set; }
    //    public string ISBN { get; set; }
    //    public bool IsPublish { get; set; }
    //    public int PublishYear { get; set; }
    //    public string LanguageName { get; set; }
    //    public string PublisherName { get; set; }
    //    public string Authors { get; set; }
    //    public string Translators { get; set; }
    //    public string Categories { get; set; }
    //    public DateTime? PublishDate { get; set; }
    //    public byte[] Image { get; set; }
    //}

    public class TM_Tasks_ViewModel
    {
        [Key]
        public long Task_Id { get; set; }
        public string Tsk_Title { get; set; }
        public string Tsk_Body { get; set; }
        public string Tsk_Owner_User_Id_Fk { get; set; }
        [Display(Name = "تاریخ ثبت")]
        public DateTime? Tsk_Create_Date { get; set; }
        public string Tsk_For_User_Id_Fk { get; set; }
        public int Tsk_App_Id_Fk { get; set; }
        public int Tsk_Dep_Id_Fk { get; set; }

        public int? Tsk_Special_Task_Id_Fk { get; set; }
        public int? Tsk_Last_Status_Task { get; set; }
        [Display(Name = "آخرین وضعیت")]
        public int? Tsk_Status { get; set; }

        public BooksSubCategoriesViewModel SubCategoriesVM { get; set; }
        public IEnumerable<TreeViewCategory> Categories { get; set; }
        public int[] CategoryID { get; set; }

        public int? Tak_Attachment_Count { get; set; }
        public string SPTask_Title { get; set; }
        [Display(Name = "اعلام کننده آخرین وضعیت")]
        public string Act_User_Worker_History_Full_Name { get; set; }
        [Display(Name = "زمان اعلام آخرین وضعیت")]
        public DateTime? ActHis_Date { get; set; }
        public string ActHis_Result { get; set; }
        public string Work_Group_Name { get; set; }
        public int Tsk_Priority { get; set; }
        public int Tsk_Down_Archived { get; set; }
        public long? Tsk_Sms_Id { get; set; }
        public DateTime? Tsk_Start_Date { get; set; }
        public DateTime? Tsk_End_Date { get; set; }

        public string Tsk_Start_Date_One { get; set; }
        public string Tsk_End_Date_One { get; set; }
        public string Tsk_Start_Date_Two { get; set; }
        public string Tsk_End_Date_Two { get; set; }

    }


    public class TM_Tasks_Create_Edit_ViewModel
    {

        [Key]
        public long? Task_Id { get; set; }
        public string Tsk_Title { get; set; }
        public string Tsk_Body { get; set; }
        public string Tsk_Owner_User_Id_Fk { get; set; }
        public DateTime? Tsk_Create_Date { get; set; }
        public string Tsk_For_User_Id_Fk { get; set; }
        public int Tsk_App_Id_Fk { get; set; }
        public int Tsk_Dep_Id_Fk { get; set; }
        public int Tsk_Reference_Type_Id_Fk { get; set; }
        public string New_Group_Name { get; set; }
        public int? Tsk_Special_Task_Id_Fk { get; set; }

        public TM_Tasks_Create_Edit_ViewModel(BooksSubCategoriesViewModel _SubCategoriesVM)
        {
            SubCategoriesVM = _SubCategoriesVM;
        }
        public TM_Tasks_Create_Edit_ViewModel()
        {

        }
        public BooksSubCategoriesViewModel SubCategoriesVM { get; set; }
        public IEnumerable<TreeViewCategory> Categories { get; set; }
        public int[] CategoryID { get; set; }



        public List<TM_Special_Task_Type_Fields> TM_Special_Task_Type_Fields { get; set; }
        //public IEnumerable<FieldsValue> FieldsValues { get; set; }  
        public string[] FieldValues { get; set; }
        public string[] FieldName { get; set; }
        public string[] FieldLabel { get; set; }



        public IEnumerable<TM_File_ViewModel> files { get; set; }
        public int SelectTaskType { get; set; }
        public int Tsk_Priority { get; set; }

        public string Tsk_Start_Date { get; set; }
        public string Tsk_End_Date { get; set; }

    }

    public class TM_Departments_Create_Edit_ViewModel
    {

        public TM_Departments_Create_Edit_ViewModel(DepartmentsSubCategoriesViewModel _SubCategoriesVM)
        {
            SubCategoriesVM = _SubCategoriesVM;
        }
        public TM_Departments_Create_Edit_ViewModel()
        {

        }
        public DepartmentsSubCategoriesViewModel SubCategoriesVM { get; set; }
        public IEnumerable<DepartmentTreeViewCategory> Categories { get; set; }
        public int[] CategoryID { get; set; }

        public string New_Group_Name { get; set; }

        public List<TM_Party_ViewModel> PartyChart { get; set; }

        public int? Party_Id { get; set; }


    }

    public class TM_Tasks_Create_Edit_ViewModel_Index
    {

        [Key]
        public long? Task_Id { get; set; }
        public string Tsk_Title { get; set; }
        public string Tsk_Body { get; set; }
        public string Tsk_Owner_User_Id_Fk { get; set; }
        public DateTime? Tsk_Create_Date { get; set; }
        public string Tsk_For_User_Id_Fk { get; set; }
        public int Tsk_App_Id_Fk { get; set; }
        public int Tsk_Dep_Id_Fk { get; set; }
        public string New_Group_Name { get; set; }

        public List<TreeViewCategory> AllCategory { get; set; }
        public BooksSubCategoriesViewModel SubCategoriesVM { get; set; }
        public IEnumerable<TreeViewCategory> Categories { get; set; }
        public int[] CategoryID { get; set; }

    }
    public class TM_Activity_ViewModel

    {



        [Key]
        public long Act_Id { get; set; }
        public long? Act_Task_Id_Fk { get; set; }
        public string Act_Owner_User_Id_Fk { get; set; }
        public string Act_Task_Title { get; set; }
        [Display(Name = "زمان ارجاع")]
        public DateTime? Act_Create_Date { get; set; }
        public DateTime? Act_From_Date { get; set; }
        public DateTime? Act_To_Date { get; set; }
        public string Act_Asigner_Id_Fk { get; set; }
        public string Act_Worker_Id_Fk { get; set; }
        public int? Act_Type_PC { get; set; }
        public int? Act_Priority { get; set; }
        public int? Act_Status { get; set; }
        public string Act_Result { get; set; }
        public DateTime? Act_Result_Date { get; set; }
        public string Act_Description { get; set; }
        public string Act_Body { get; set; }
        public int? Act_Dep_Asigner_Id_Fk { get; set; }
        public int? Act_Dep_Worker_Id_Fk { get; set; }
        public int? Act_Action_No { get; set; }
        public int? Act_App_Id_Fk { get; set; }
        [Display(Name = "ارجاع دهنده")]
        public string Act_User_Assigner_Full_Name { get; set; }
        [Display(Name = "انجام دهنده")]

        public string Act_User_Worker_Full_Name { get; set; }
        [Display(Name = "آخرین وضعیت")]
        public int? Act_Status_His { get; set; }
        public int? Act_Attachment_Count { get; set; }

        public string Act_User_Worker_History_Full_Name { get; set; }

        public int? His_Last_Record { get; set; }
        public string Act_Worker_History_Id_Fk { get; set; }

        public DateTime? ActHis_Date { get; set; }
        public string ActHis_Result { get; set; }


        public int Act_Archive_For_Asigner { get; set; }
        public int Act_Archive_For_Worker { get; set; }
        public string Work_Group_Name { get; set; }

        //public string TaskFlow { get; set; }

        //public string ActHis_User_Id_Fk { get; set; }
        public int Act_Activity_Type { get; set; }
        public long? Act_Tsk_Reference_Id_Fk { get; set; }
        public int? Act_Tsk_Reference_Type_Id_Fk { get; set; }
        public int? Act_Count { get; set; }
        public bool Act_Is_Private { get; set; }
        [Display(Name = "نوع کالای درخواستی")]
        public string Act_Product_Type { get; set; }

    }

    public class ActivityView
    {
        [Key]
        public long Act_Id { get; set; }
        public string Act_Task_Title { get; set; }
        public string Act_Create_Date { get; set; }
        public string Act_From_Date { get; set; }
        public string Act_To_Date { get; set; }
        public string Act_Status_His { get; set; }
        public string ActHis_Date { get; set; }
        public string Act_User_Assigner_Full_Name { get; set; }
        public string ActHis_Result { get; set; }
        public string Act_User_Worker_History_Full_Name { get; set; }
    }

    public class TM_Activity_Create_Edit_ViewModel

    {



        [Key]
        public long Act_Id { get; set; }
        public long? Act_Task_Id_Fk { get; set; }
        public string Act_Owner_User_Id_Fk { get; set; }
        public string Act_Task_Title { get; set; }
        public DateTime? Act_Create_Date { get; set; }
        public DateTime? Act_From_Date { get; set; }
        public string Act_From_Date_Text { get; set; }
        public DateTime? Act_To_Date { get; set; }
        public string Act_To_Date_Text { get; set; }
        public string Act_Asigner_Id_Fk { get; set; }
        public string Act_Worker_Id_Fk { get; set; }
        public int? Act_Type_PC { get; set; }
        public int? Act_Priority { get; set; }
        public string Act_Description { get; set; }
        public string Act_Body { get; set; }
        public int? Act_Dep_Asigner_Id_Fk { get; set; }
        public int? Act_Dep_Worker_Id_Fk { get; set; }
        public int? Act_Status { get; set; }
        public string Act_Result { get; set; }
        public DateTime? Act_Result_Date { get; set; }
        public int? Act_Action_No { get; set; }
        public int? Act_App_Id_Fk { get; set; }
        public int? Act_Tsk_Grp_Id_Fk { get; set; }
        public int? Act_Tsk_Special_Task_Id_Fk { get; set; }
        public long? Act_Tsk_Reference_Id_Fk { get; set; }
        public int? Act_Tsk_Exter_Inter_Reference_Type { get; set; }
        public int? Act_Tsk_Reference_Type_Id_Fk { get; set; }
        public int Act_Activity_Type { get; set; }
        public int Act_Activity_Type_Reference_Id { get; set; }
        public bool Act_Is_Private { get; set; }
        public string Act_Product_Type { get; set; }


        public TM_Activity_Create_Edit_ViewModel(BooksSubCategoriesViewModel _SubCategoriesVM)
        {
            SubCategoriesVM = _SubCategoriesVM;
        }
        public TM_Activity_Create_Edit_ViewModel()
        {

        }
        public BooksSubCategoriesViewModel SubCategoriesVM { get; set; }
        public IEnumerable<TreeViewCategory> Categories { get; set; }
        public int[] CategoryID { get; set; }





        public List<TM_Special_Task_Type_Fields> TM_Special_Task_Type_Fields { get; set; }
        public List<TM_Task_Special_Fileds_Value> TM_Task_Special_Fileds_Value { get; set; }
        //public IEnumerable<FieldsValue> FieldsValues { get; set; }  
        public string[] FieldValues { get; set; }
        public string[] FieldName { get; set; }
        public string[] FieldLabel { get; set; }
        public int[] FieldType { get; set; }



        public IEnumerable<TM_File_ViewModel> files { get; set; }
        public int? SelectTaskType { get; set; }
        public int Act_Last_Activity_Of_Task { get; set; }




    }




    public class TM_File_ViewModel

    {
        public IFormFile Upload_File { get; set; }
    }


    public class TM_Party_ViewModel

    {

        [Key]
        public int Prt_Id { get; set; }

        public long Prt_PartyID { get; set; }
        public int Prt_Title { get; set; }
        public string Prt_FirstName { get; set; }
        public string Prt_LastName { get; set; }
        public string Prt_FullName { get; set; }
        public string Prt_National_Code { get; set; }
        public int Prt_Gender { get; set; }
        public string Prt_Nationality { get; set; }
        public string Prt_Allegiance { get; set; }
        public int Prt_Religion { get; set; }
        public int Prt_Subreligion { get; set; }
        public string Prt_Mobile { get; set; }
        public string Prt_IDNumber { get; set; }
        public string Prt_IDSerial { get; set; }
        public string Prt_FatherName { get; set; }
        public long Prt_BirthPlaceRef { get; set; }
        public string Prt_BirthPlace { get; set; }
        //public DateTime? Prt_BirthDate { get; set; }
        public string Prt_BirthDate { get; set; }
        public DateTime? Prt_IssuanceDate { get; set; }
        public long Prt_IssuancePlaceRef { get; set; }
        public string Prt_IssuancePlace { get; set; }
        public string Prt_Economical_Code { get; set; }
        public string Prt_Record_Code { get; set; }
        public string Prt_CompanyName { get; set; }
        public string Prt_Code { get; set; }
        public string Prt_Type_Person_Company { get; set; }
        public long? Prt_Creator { get; set; }
        public DateTime? Prt_Created_Date { get; set; }
        public string Prt_LastModifier { get; set; }
        public string Prt_LastModificationDate { get; set; }
        public string Prt_Phone_Main { get; set; }
        public int Prt_MaritalStatus { get; set; }
        public int Prt_EducationDegree { get; set; }
        public DateTime? Prt_MarriageDate { get; set; }
        public long Prt_CustomerID { get; set; }
        public string Prt_NumberOfCustomer { get; set; }
        public string Prt_SecondCode { get; set; }
        public int Prt_StateOfCustomer { get; set; }
        public DateTime? Prt_DeclarationDateOfCustomer { get; set; }
        public long Prt_RepresenterRef { get; set; }
        public long Prt_SupplierID { get; set; }
        public Boolean? Prt_IsActive { get; set; }
        public int Prt_TypeOfSupplier { get; set; }
        public DateTime? Prt_StartDate { get; set; }
        public string Prt_NumberOfSupplier { get; set; }
        public string Prt_DesOfSup { get; set; }
        public long Prt_EmployeeID { get; set; }
        public string Prt_CodeOfEmployee { get; set; }
        public int Prt_StatusOfEmployee { get; set; }
        public long Prt_UserID { get; set; }
        public string Prt_NameOfUser { get; set; }
        public int Prt_Status { get; set; }
        public long Prt_AgentID { get; set; }
        public long Prt_NumberOfAgent { get; set; }
        //public string Prt_NameOfAgent { get; set; }
        public string Prt_PhoneNumber { get; set; }
        public int Prt_StateOfAgent { get; set; }
        public string Prt_Description { get; set; }
        public string Prt_Rating { get; set; }
        public string Prt_Id_Accounts { get; set; }
        public string Prt_Id_Leads { get; set; }
        public string Prt_Id_Contacts { get; set; }
        public string Prt_Numberofparty_Sarv { get; set; }
        public string Prt_Post { get; set; }
        public string Prt_Industry { get; set; }
        public string Prt_Subindustry { get; set; }
        public string Prt_SMS_Number { get; set; }
        public string Prt_Fax_Number { get; set; }
        public string Prt_Campaign_Id { get; set; }
        public string Prt_Campaign_Name { get; set; }
        public string Prt_Website { get; set; }
        public string Prt_Converted { get; set; }
        public string Prt_Lead_Source { get; set; }
        public string Prt_StateOfSarv { get; set; }
        public string Prt_Contact_Id { get; set; }
        public string Prt_Account_Id { get; set; }
        public string Prt_Account_Type { get; set; }
        public string Prt_Parent_Id { get; set; }
        public string Prt_User_Laboratory { get; set; }
        public string Prt_User_Saw_and_Saw_Blade { get; set; }
        public string Prt_User_Metal_Price { get; set; }
        public string Prt_Product_Request { get; set; }
        public string Prt_Date_Referral { get; set; }
        public string Prt_Mail { get; set; }
        public string Prt_Competitor { get; set; }
        public string Prt_Source_Of_Employees { get; set; }
        public string Prt_Has_Campaign_Name { get; set; }
        public string Prt_Department { get; set; }
        public int Prt_Rahkaran_SARV { get; set; }
        public int Prt_Type_Customer_Employee { get; set; }
        public string Prt_Needed_Name { get; set; }
        public string Prt_User_Id_Fk { get; set; }
        public int? Prt_Type { get; set; }
        public int? Prt_Department_Id_Fk { get; set; }
        public string Dep_Title { get; set; }
        public string Prt_Post_Code { get; set; }
        public string Prt_Address_Main { get; set; }
    }

    //public class BooksSubCategoriesViewModel
    //{
    //    public BooksSubCategoriesViewModel(List<TreeViewCategory> _Categories, int[] _CategoryID)
    //    {
    //        Categories = _Categories;
    //        CategoryID = _CategoryID;
    //    }

    //    public List<TreeViewCategory> Categories { get; set; }
    //    public int[] CategoryID { get; set; }
    //}


    public class TM_Tasks_Paging
    {

        [Key]
        public long? Task_Id { get; set; }
        public string Tsk_Title { get; set; }
        public string Tsk_Body { get; set; }
        public string Tsk_Owner_User_Id_Fk { get; set; }
        public DateTime? Tsk_Create_Date { get; set; }
        public string Tsk_For_User_Id_Fk { get; set; }
        public int Tsk_App_Id_Fk { get; set; }
        public int Tsk_Dep_Id_Fk { get; set; }
        public string New_Group_Name { get; set; }



    }

    public class TM_Tasks_Tree
    {



        public TM_Tasks_Tree(BooksSubCategoriesViewModel _SubCategoriesVM)
        {
            SubCategoriesVM = _SubCategoriesVM;
        }
        public TM_Tasks_Tree()
        {

        }
        public BooksSubCategoriesViewModel SubCategoriesVM { get; set; }
        public IEnumerable<TreeViewCategory> Categories { get; set; }
        public int[] CategoryID { get; set; }

    }

    public class TreePagingViewModel
    {
        public List<TM_Tasks> TM_Tasks_List { get; set; }

    }


    public class TM_Activity_History_List_Query_ViewModel

    {
        public List<TM_Activity_History_List_Query> TM_Activity_History_List_Query_All { get; set; }

    }

    public class TM_Task_Needs_Check_List_Query_ViewModel

    {
        public List<TM_Task_Needs_Check> TM_Task_Needs_Check_All { get; set; }

    }

    public class TM_Task_Needs_Check_ViewModel

    {
        [Key]
        public long Tchk_Id { get; set; }
        public long Tchk_Task_Id_Fk { get; set; }
        public string Tchk_Person_Need { get; set; }
        public string Tchk_Person_User_Id { get; set; }
        public string Tchk_Department_Need { get; set; }
        public string Tchk_Action1 { get; set; }
        public string Tchk_Action2 { get; set; }
        public string Tchk_Action3 { get; set; }
        public string Tchk_Action4 { get; set; }
        public string Tchk_Action5 { get; set; }

    }



    public class TM_Task_Attachments_ViewModel

    {
        [Key]
        public long TAtt_Id { get; set; }
        public long TAtt_Task_Id_Fk { get; set; }
        public string TAtt_Title { get; set; }
        public string TAtt_File_Name { get; set; }
        public string TAtt_File_Type { get; set; }
        public string TAtt_File_Link { get; set; }
        public string TAtt_Description { get; set; }
        public long TAtt_Activity_Id { get; set; }
        public DateTime TAtt_Date { get; set; }
        public string TAtt_User_Id_Fk { get; set; }

    }
    public class E_Instruction_ViewModel
    {
        [Key]
        public int Ins_Id { get; set; }
        public string Ins_Name { get; set; }
        public string Ins_Text { get; set; }
        public string Ins_User_Id_Fk { get; set; }
        public string UserFullName { get; set; }
        public DateTime Ins_Date { get; set; }
        public string Ins_Departments_Text { get; set; }
    }
    public class E_Rules_ViewModel
    {
        [Key]
        public int Rul_Id { get; set; }
        public string Rul_Name { get; set; }
        public string Rul_Text { get; set; }
        public string Rul_User_Id_Fk { get; set; }
        public string UserFullName { get; set; }
        public DateTime Rul_Date { get; set; }
        public string Rul_Departments_Text { get; set; }
    }
    //public class E_Proceedings_ViewModel
    //{
    //    [Key]
    //    public int Pro_Id { get; set; }
    //    public string Pro_Name { get; set; }
    //    public string Pro_Text { get; set; }
    //    public string Pro_User_Id_Fk { get; set; }
    //    public string UserFullName { get; set; }
    //    public DateTime Pro_Date { get; set; }
    //    public string Pro_Departments_Text { get; set; }
    //}
    public class E_Proceedings_ViewModel
    {
        [Key]
        public int Pro_Id { get; set; }
        public string Pro_Name { get; set; }
        public string Pro_Text { get; set; }
        public string Pro_User_Id_Fk { get; set; }
        public string UserFullName { get; set; }
        public DateTime Pro_Date { get; set; }
        public string Pro_Departments_Text { get; set; }
        public bool Pro_Type { get; set; }
        public string Pro_Number { get; set; }
        public DateTime? Pro_Meeting_Date { get; set; }
        public string Pro_Present_Employees_Ids { get; set; }
        public string Pro_Present_Employees_Fullnames { get; set; }
        public string Pro_Assigned_Expert_Id { get; set; }
        public string Pro_Assigned_Expert_Fullnames { get; set; }
        public string Pro_Actions { get; set; }
        public string Pro_Review_Result { get; set; }
        public DateTime? Pro_Follow_Up_Date { get; set; }
        public bool Pro_Needs_Follow_Up { get; set; }
        public string Pro_Description { get; set; }
        public string Pro_Start_Time { get; set; }
        public string Pro_Meeting_Secretary_Id { get; set; }
        public string Pro_Secretary_Part { get; set; }
        public string Pro_Unit_Head_Id { get; set; }
        public DateTime? Pro_Assigned_Expert_End_Date { get; set; }
        public string Pro_Meeting_Decision_FollowUp { get; set; }
        public int Pro_Status { get; set; }
        public bool Pro_IsDelete { get; set; }
        public int? Act_Status_His { get; set; }
        public string ActHis_Result { get; set; }
        public string Act_User_Worker_History_Full_Name { get; set; }
    }

    public class E_Proceedings_ViewModel_pagging
    {
        public List<E_Proceedings_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class E_Duties_ViewModel
    {
        [Key]
        public int Dut_Id { get; set; }
        public string Dut_Name { get; set; }
        public string Dut_Text { get; set; }
        public string Dut_User_Id_Fk { get; set; }
        public string UserFullName { get; set; }
        public DateTime Dut_Date { get; set; }
        public string Dut_Departments_Text { get; set; }
    }
    public class TM_Task_Attachments_List_Query_ViewModel

    {
        public List<TM_Task_Attachments_Query> TM_Task_Attachments_List_Query_All { get; set; }

    }

    public class TM_Special_Task_Type_Fields_ViewModel

    {
        [Key]
        public long ActSpFdData_Id { get; set; }
        public long ActSpFdData_Activity_Id_Fk { get; set; }
        public string ActSpFdData_Field_Name { get; set; }
        public string ActSpFdData_Field_Value { get; set; }
        public long ActSpFdData_Task_Id_Fk { get; set; }
        public long ActSpFdData_Task_Type_Id_Fk { get; set; }



    }

    public class FieldsValue
    {


        public string CurrentValues { get; set; }

    }

    public class TM_Version_ViewModel

    {

        [Key]
        public int ApVer_Id { get; set; }
        public DateTime ApVer_Date { get; set; }
        public int ApVer_No { get; set; }
        public string ApVer_Number { get; set; }
        public string ApVer_User_Id_Fk { get; set; }
        public string ApVer_Desc { get; set; }

    }




    public class TM_Party_List_ViewModel

    {
        public List<TM_Party_ViewModel> TM_Party_ViewModel_List_For_Index { get; set; }

    }

    public class TM_Books_Sentence_ViewModel

    {

        [Key]
        public int BoSe_Id { get; set; }
        public string BoSe_User_Id_Fk { get; set; }
        public string BoSe_Sentence { get; set; }
        public string BoSe_Book_Name { get; set; }
        public string BoSe_Book_Writer { get; set; }
        public DateTime BoSe_Create_Date { get; set; }
        public int BoSe_Is_Public { get; set; }




    }

    public class TM_Personal_Files_Manager_ViewModel
    {
        [Key]
        public int FiMa_Id { get; set; }
        public string FiMa_User_Id_Fk { get; set; }
        public string FiMa_File_Path { get; set; }
        public string FiMa_File_Name { get; set; }
        public string FiMa_File_Description { get; set; }
        public DateTime FiMa_Create_Date { get; set; }
        public int FiMa_File_Group_Id_Fk { get; set; }

        public IFormFile Personal_File { get; set; }
    }

    public class TM_REFRENCE_TABLE_MASTER_ViewModel
    {
        [Key]
        public int Master_Table_Id_Name { get; set; }
        public DateTime Master_Table_Create_Date_Name { get; set; }
        public string Master_Table_User_Id_Fk_Name { get; set; }
        public int Master_Table_dep_Id_Fk_Name { get; set; }
        public DateTime Master_Table_Date1_Name { get; set; }
        public DateTime Master_Table_Date2_Name { get; set; }
        public int Master_Table_Select1_Name { get; set; }
        public int Master_Table_Select2_Name { get; set; }
        public bool Master_Table_Check1_Name { get; set; }
        public bool Master_Table_Check2_Name { get; set; }
        public string Master_Table_Text1_Name { get; set; }
        public string Master_Table_Text2_Name { get; set; }
        public string Master_Table_Text3_Name { get; set; }
        public string Master_Table_Text4_Name { get; set; }
        public string Master_Table_Text5_Name { get; set; }
        public string Master_Table_Text6_Name { get; set; }
        public string Master_Table_Text7_Name { get; set; }
        public string Master_Table_Text8_Name { get; set; }
    }

    public class TM_REFERENCE_TABLE_MASTER_ATTACHMENTS_ViewModel
    {
        [Key]
        public int Att_Id { get; set; }
        public DateTime Att_Create_Date { get; set; }
        public string Att_User_Id_Fk { get; set; }
        public int Att_Master_Id_Fk { get; set; }
        public string Att_File_Name { get; set; }
        public string Att_File_Link { get; set; }
        public string Att_Description { get; set; }

    }

    public class TM_Suggestions_ViewModel
    {
        [Key]
        public int Sug_Id { get; set; }
        public DateTime Sug_Create_Date { get; set; }
        public string Sug_User_Id_Fk { get; set; }
        public int Sug_dep_Id_Fk { get; set; }
        public string Sug_Subject { get; set; }
        public string Sug_Body { get; set; }
        public string Sug_Type_Id { get; set; }
        public string Sug_Type_Text { get; set; }
        public int Sug_For_Dep_Id { get; set; }
        public string User_Full_Name { get; set; }
        public string Creator_Full_Name { get; set; }
        public string Sug_Create_Date_Text { get; set; }
        public int Sug_No { get; set; }
        public int Sug_Status { get; set; }
        public string Sug_Creator_User_Id_Fk { get; set; }
        public string Sug_Creator_User_Text_Fk { get; set; }
        public string Sug_Status_Reason { get; set; }
        public int? Act_Status_His { get; set; }
        public string ActHis_Result { get; set; }
        public string Act_User_Worker_History_Full_Name { get; set; }
        public string ActHis_Worker_User_Id_Fk { get; set; }
        public long? Sug_Reward { get; set; }
        public int Sug_Sussestion_Criticism_Type { get; set; }
        public bool Sug_IsDeleted { get; set; }
        public int? Sug_PartID_FK { get; set; }
        public string Part_Name { get; set; }
    }
    public class TM_Suggestions__pagging
    {
        public List<TM_Suggestions_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }



    public class TM_Criticism_ViewModel
    {
        [Key]
        public int Sug_Id { get; set; }
        public DateTime Sug_Create_Date { get; set; }
        public string Sug_User_Id_Fk { get; set; }
        public int Sug_dep_Id_Fk { get; set; }
        public string Sug_Subject { get; set; }
        public string Sug_Body { get; set; }
        public string Sug_Type_Id { get; set; }
        public string Sug_Type_Text { get; set; }
        public int Sug_For_Dep_Id { get; set; }
        public string User_Full_Name { get; set; }
        public string Creator_Full_Name { get; set; }


        public string Sug_Create_Date_Text { get; set; }
        public int Sug_No { get; set; }
        public int Sug_Status { get; set; }
        public string Sug_Creator_User_Id_Fk { get; set; }
        public string Sug_Creator_User_Text_Fk { get; set; }
        public string Sug_Status_Reason { get; set; }
        public int? Act_Status_His { get; set; }
        public string ActHis_Result { get; set; }
        public string Act_User_Worker_History_Full_Name { get; set; }

        public long? Sug_Reward { get; set; }
        public int Sug_Sussestion_Criticism_Type { get; set; }
    }
    public class Read_Suggestions_ViewModel
    {
        [Key]
        public int Sug_Id { get; set; }
        public DateTime Sug_Create_Date { get; set; }
        public string Sug_User_Id_Fk { get; set; }
        public int Sug_dep_Id_Fk { get; set; }
        public string Sug_Subject { get; set; }
        public string Sug_Body { get; set; }
        public string Sug_Type_Id { get; set; }
        public string Sug_Type_Text { get; set; }
        public int Sug_For_Dep_Id { get; set; }
        public string User_Fisrt_Name { get; set; }
        public string User_Last_Name { get; set; }
        public string Creator_First_Name { get; set; }
        public string Creator_Last_Name { get; set; }


        //public string Sug_Create_Date_Text { get; set; }
        public int Sug_No { get; set; }
        public int Sug_Status { get; set; }
        public string Sug_Creator_User_Id_Fk { get; set; }
        public string Sug_Creator_User_Text_Fk { get; set; }
        public string Sug_Status_Reason { get; set; }
        public long Sug_Reward { get; set; }
    }

    public class Read_Criticism_ViewModel
    {
        [Key]
        public int Sug_Id { get; set; }
        public DateTime Sug_Create_Date { get; set; }
        public string Sug_User_Id_Fk { get; set; }
        public int Sug_dep_Id_Fk { get; set; }
        public string Sug_Subject { get; set; }
        public string Sug_Body { get; set; }
        public string Sug_Type_Id { get; set; }
        public string Sug_Type_Text { get; set; }
        public int Sug_For_Dep_Id { get; set; }
        public string User_Fisrt_Name { get; set; }
        public string User_Last_Name { get; set; }
        public string Creator_First_Name { get; set; }
        public string Creator_Last_Name { get; set; }


        //public string Sug_Create_Date_Text { get; set; }
        public int Sug_No { get; set; }
        public int Sug_Status { get; set; }
        public string Sug_Creator_User_Id_Fk { get; set; }
        public string Sug_Creator_User_Text_Fk { get; set; }
        public string Sug_Status_Reason { get; set; }
        public long Sug_Reward { get; set; }
    }

    //public class TM_Suggestions_ViewModel
    //{
    //    [Key]
    //    public int Sug_Id { get; set; }
    //    public DateTime Sug_Create_Date { get; set; }
    //    public string Sug_User_Id_Fk { get; set; }
    //    public int Sug_dep_Id_Fk { get; set; }
    //    public string Sug_Subject { get; set; }
    //    public string Sug_Body { get; set; }
    //    public int Sug_Type { get; set; }
    //    public int Sug_For_Dep_Id { get; set; }
    //    public string User_Full_Name { get; set; }
    //    public string Creator_Full_Name { get; set; }


    //    public string Sug_Create_Date_Text { get; set; }
    //    public int Sug_No { get; set; }
    //    public int Sug_Status { get; set; }
    //    public string Sug_Creator_User_Id_Fk { get; set; }
    //}
    public class Temp_Fast_Qutation_Header_List_Print_ViewModel
    {
        //[Key]
        public List<Temp_Fast_Qutation_Detail> AllDetail { get; set; }
        public int FQH_Id { get; set; }

        public long FQH_Number { get; set; }
        public string FQH_Customer_Name { get; set; }
        public string FQH_Customer_No { get; set; }
        public string FQH_Phone { get; set; }
        public string FQH_Mobile { get; set; }
        public DateTime? FQH_Create_Date { get; set; }
        public int? FQH_Oficial { get; set; }
        public DateTime? FQH_SendToCustomer_Date { get; set; }
        public DateTime? FQH_CustomerAnswer_Date { get; set; }
        public int? FQH_Final_Status { get; set; }
        public long? FQH_Total_Price { get; set; }
        public long? FQH_Tax { get; set; }
        public long? FQH_Discount { get; set; }
        public long? FQH_Additions { get; set; }
        public string FQH_User_Id_Fk { get; set; }
        public string FQH_Desc { get; set; }
        public string User_FullName { get; set; }
        public long FQH_Number_Rah { get; set; }
        public string FQH_How_Pay { get; set; }
        public int? FQH_Tax_Status { get; set; }
        public int? FQH_Deleted { get; set; }
        public string UserRole { get; set; }
        public string Price_Text { get; set; }
        public string Total_Price_Text { get; set; }

        public string User_FullName2 { get; set; }
        public IFormFile Qutation_File_Invoice { get; set; }
        public string FQH_File_Name { get; set; }

        public int? FQH_Type { get; set; }

        public int? FQH_SMS_Sent { get; set; }
        public string User_FullName3 { get; set; }
        public string FQH_Massage_Recived_Code { get; set; }
        public string FQH_Massage_Recived_Date { get; set; }
        public long? Tatal_price_Header { get; set; } = 0;

        public string FQH_Create_Date_Shamsi { get; set; }
        public string FQH_Qutation_Price { get; set; }

        public string FQH_Final_Status_Text { get; set; }
        public string FQH_Tax_Status_Text { get; set; }

    }
    public class TM_Suggestion_Attachments_List_Query_ViewModel

    {
        public List<TM_Suggestion_Attachments_Query> TM_Suggestion_Attachments_List_Query_All { get; set; }

    }
    public class TM_Request_From_Sotware_Department_Attachments_List_Query_ViewModel

    {
        public List<TM_Request_From_Sotware_Department_Attachments_Query> TM_Request_From_Sotware_Department_Attachments_Query_All { get; set; }

    }
    public class E_Instruction_Attachments_List_Query_ViewModel

    {
        public List<E_Instruction_Attachments_Query> E_Instruction_Attachments_List_Query_All { get; set; }

    }

    public class E_Rules_Attachments_List_Query_ViewModel

    {
        public List<E_Rules_Attachments_Query> E_Rules_Attachments_List_Query_All { get; set; }

    }
    public class E_Duties_Attachments_List_Query_ViewModel

    {
        public List<E_Duties_Attachments_Query> E_Duties_Attachments_List_Query_All { get; set; }

    }
    public class E_Proceedings_Attachments_List_Query_ViewModel

    {
        public List<E_Proceedings_Attachments_Query> E_Proceedings_Attachments_List_Query_All { get; set; }

    }

    public class TM_Clue_ViewModel
    {
        [Key]
        public int Clu_Id { get; set; }
        public int Clu_Type { get; set; }
        public string Clu_Title { get; set; }
        public string Clu_First_Name { get; set; }
        public string Clu_Last_Name { get; set; }
        public string Clu_Company_Name { get; set; }
        public int Clu_Refrence { get; set; }
        public string Clu_Campain { get; set; }
        public string Clu_Post { get; set; }
        public int Clu_Status { get; set; }
        public string Clu_Office_Tel { get; set; }
        public string Clu_Main_Tel { get; set; }
        public string Clu_Mobile_Tel { get; set; }
        public string Clu_Factory_Tel { get; set; }
        public string Clu_Fax_Tel { get; set; }
        public int Clu_Industry_Id_Fk { get; set; }
        public string Clu_Request_Product_Name { get; set; }
        public string Clue_Email { get; set; }
        public string Clu_Area { get; set; }
        public string Clu_Address { get; set; }
        public string Clu_Description { get; set; }
        public string Clu_User_Id_Fk { get; set; }
        public string Clu_By_User_Id_Fk { get; set; }
        public DateTime Clu_Create_Date { get; set; }

        public string User_Full_Name { get; set; }
        public string Creator_Full_Name { get; set; }


    }

    public class TM_Stock_Transportation_ViewModel
    {
        [Key]
        [Display(Name = "شناسه")]
        public int Tra_Id { get; set; }
        public string Tra_Store_Id { get; set; }
        [Display(Name = "مکان")]
        public string StoreName { get; set; }
        public int Tra_Car_Type { get; set; }
        [Display(Name = "نوع خودرو")]
        public string Tra_Car_Type_Name { get; set; }
        [Display(Name = "مالکیت خودرو")]
        public int Tra_Owner_Car { get; set; }
        [Display(Name = "نام باربری")]
        public string Tra_Freight_Name { get; set; }
        [Display(Name = "نام راننده")]
        public string Tra_Driver_Name { get; set; }
        public string Tra_National_Code { get; set; }
        [Display(Name = "شماره پلاک")]
        public string Tra_Car_Plaque { get; set; }
        [Display(Name = "شماره همراه راننده")]
        public string Tra_Driver_Mobile { get; set; }
        [Display(Name = "وزن بار")]
        public string Tra_Load_weight { get; set; }
        [Display(Name = "تاریخ دقیق ورود")]
        public DateTime? Tra_Enter_To_Stock_Date { get; set; }
        public string Tra_Enter_To_Stock_Date_Text { get; set; }
        [Display(Name = "ساعت دقیق ورود")]
        public string Tra_Enter_To_Stock_Time { get; set; }
        [Display(Name = "تاریخ دقیق خروج")]
        public DateTime? Tra_Exit_From_Stock_Date { get; set; }
        public string Tra_Exit_From_Stock_Date_Text { get; set; }
        [Display(Name = "ساعت دقیق خروج")]
        public string Tra_Exit_From_Stock_Time { get; set; }
        [Display(Name = "تاریخ هماهنگ شده")]
        public DateTime? Tra_PossibleEnter_To_Stock_Date { get; set; }
        public string Tra_PossibleEnter_To_Stock_Date_Text { get; set; }
        [Display(Name = "ساعت هماهنگ شده")]
        public string Tra_PossibleEnter_To_Stock_Time { get; set; }
        [Display(Name = "کد مشتری")]
        public string Tra_Customer_Id { get; set; }
        [Display(Name = "نام مشتری")]
        public string Tra_Customer_Name { get; set; }
        [Display(Name = "شماره حواله")]
        public string Tra_Order_No { get; set; }
        public DateTime? Tra_Delivery_Date_By_Customer { get; set; }
        public string Tra_Delivery_Date_By_Customer_Text { get; set; }
        public DateTime? Tra_Delivery_Date_By_Buyer { get; set; }
        public string Tra_Delivery_Date_By_Buyer_Text { get; set; }
        public DateTime? Tra_Delivery_Date_By_Celler { get; set; }
        public string Tra_Delivery_Date_By_Celler_Text { get; set; }
        public DateTime? Tra_Delivery_Date_By_Discharge { get; set; }
        public string Tra_Delivery_Date_By_Discharge_Text { get; set; }
        [Display(Name = "وضعیت")]
        public int Tra_Status { get; set; }
        public int Tra_Post_Type { get; set; }
        public int Tra_Rent_Status { get; set; }
        public decimal Tra_Rent_Price { get; set; }
        public string Tra_Waybill_Number { get; set; }
        [Display(Name = "تاریخ ثبت")]
        public DateTime? Tra_Create_Date { get; set; }
        public string Tra_User_Id_Fk { get; set; }
        [Display(Name = "کاربر ثبت کننده")]
        public string Tra_User_FullName { get; set; }
        public bool Tra_IsDeleted { get; set; }
        [Display(Name = "ساعت انتظار ماشین")]
        public string Tra_Wait_hour { get; set; }
        public string Items { get; set; }
        public string Tra_Responsible_Clearance_Id { get; set; }
        [Display(Name = "مسئول ترخیص")]
        public string Tra_Responsible_Clearance_Name { get; set; }
        public long? Tra_Responsible_Store_Id { get; set; }
        public string Tra_Responsible_Store_Name { get; set; }
        public int? Tra_PlaceType { get; set; }
        public long? Tra_Review_Id { get; set; }
        public string Tra_Review_Name { get; set; }
        public long? Tra_Office_Expert_Id { get; set; }
        public string Tra_Office_Expert_Name { get; set; }
        public long? Tra_Clearance_Expert_Id { get; set; }
        public string Tra_Clearance_Expert_Name { get; set; }
        public int? Tra_Freight_Id { get; set; }
        public string Tra_Description { get; set; }
        public DateTime? Tra_MinDate { get; set; }
        public string Tra_MinDate_Text { get; set; }
        [Display(Name = "فاصله زمانی (روز)")]
        public string Tra_Wait_day { get; set; }
        [Display(Name = "وزن باسکول")]
        public string Tra_Scale_Weight { get; set; }
        [Display(Name = "توضیحات انبار")]
        public string Tra_Store_Description { get; set; }
        [Display(Name = "زمان انتظار تاکنون")]
        public string Tra_WaitToNow_hour { get; set; }
        [Display(Name = "هزینه بارگیری")]
        public decimal? Tra_Loading_Cost { get; set; }
        [Display(Name = "نوع تسویه")]
        public int? Tra_Settlement_Type { get; set; }
        public int? Tra_Company_Id { get; set; }
        [Display(Name = "شرکت")]
        public string Tra_Company_Name { get; set; }
    }

    public class TM_Request_For_Employee_ViewModel
    {
        [Key]
        public int ReqEmp_Id { get; set; }
        public DateTime ReqEmp_Date { get; set; }
        public string ReqEmp_Requester_User_Id_Fk { get; set; }
        public string ReqEmp_Requester_Use_FullName { get; set; }
        public string ReqEmp_Requester_Post { get; set; }
        public int ReqEmp_Requester_Post_Id_Fk { get; set; }
        public int ReqEmp_Dep_Id_Fk { get; set; }
        public int ReqEmp_Importance { get; set; }
        public string ReqEmp_Reasons { get; set; }
        public string ReqEmp_Emp_Job { get; set; }
        public int ReqEmp_Gender { get; set; }
        public string ReqEmp_Age_condition { get; set; }
        public int ReqEmp_Job_Category { get; set; }
        public int ReqEmp_Education_Level { get; set; }
        public string ReqEmp_Appearance_health { get; set; }
        public string ReqEmp_Field_Study { get; set; }
        public string ReqEmp_Work_Place { get; set; }
        public string ReqEmp_Specialized_skills { get; set; }
        public string ReqEmp_General_skills { get; set; }
        public string ReqEmp_Behavioral_Characteristics { get; set; }
        public string ReqEmp_Special_Responsibilities { get; set; }
        public string ReqEmp_Public_Responsibilities { get; set; }
        public string ReqEmp_Descriptions { get; set; }
        public string ReqEmp_Boss_Opinion { get; set; }
        public string ReqEmp_Manager_Opinion { get; set; }
        public int ReqEmp_Status { get; set; }
        public string ReqEmp_Status_Reason { get; set; }
        public int ReqEmp_Current_Emp_No { get; set; }
        public int ReqEmp_Request_Emp_No { get; set; }
        public DateTime? ReqEmp_Done_Date { get; set; }
        public string ReqEmp_From_Time { get; set; }
        public string ReqEmp_To_Time { get; set; }
        public bool ReqEmp_IsDeleted { get; set; }
    }
    public class TM_Request_For_Employee_ViewModel_pagging
    {
        public List<TM_Request_For_Employee_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    public class TM_Improgress_Projects_ViewModel
    {
        [Key]
        public int Impp_Id { get; set; }
        public DateTime Impp_Create_Date { get; set; }
        public string Impp_Creator_User_Id_Fk { get; set; }
        public int Impp_Creator_Dep_Id_Fk { get; set; }
        public string Impp_Project_Subject { get; set; }
        public string Impp_Project_Descriptions { get; set; }
        public string Impp_Requester_User_Id_Fk { get; set; }
        public int Impp_Requester_Dep_Id_Fk { get; set; }
        public string Impp_Reason_Of_Project { get; set; }
        public DateTime? Impp_Project_Start_Date { get; set; }
        public string Impp_Project_Start_Date_Text { get; set; }
        public DateTime? Impp_Project_End_Date { get; set; }
        public string Impp_Project_End_Date_Text { get; set; }
        public int Impp_Project_Status { get; set; }
        public string Impp_Project_Actions { get; set; }
        public string Impp_Project_Creator_Full_Name { get; set; }
        public string Impp_Project_Requester_Full_Name { get; set; }
        public int Impp_Priority { get; set; }
        public int Impp_Score { get; set; }
        public int Impp_Number { get; set; }
        public string Impp_Problem { get; set; }
        public int? Impp_Type { get; set; }
        public string Impp_Last_Edit_User_Id_Fk { get; set; }
        public DateTime? Impp_Last_Edit_Date { get; set; }
        public bool Impp_Deleted { get; set; }
        public string Impp_LastEdit_User_FullName { get; set; }
        public string Impp_Worker_User_Id_Fk { get; set; }
        public string Impp_Editor_User_Id_Fk { get; set; }
        public DateTime? Impp_Needed_Do_Date { get; set; }
        public string Impp_Needed_Do_Date_Text { get; set; }
        public DateTime? Impp_Needed_Down_Date { get; set; }
        public string Impp_Needed_Down_Date_Text { get; set; }

        public string Impp_Worker_User_Id_Fk_Full_Name { get; set; }

        public string Impp_Editor_User_Id_Fk_Full_Name { get; set; }
        public int? Impp_Difficulty { get; set; }

        public string Impp_Module_Name { get; set; }
        public string Impp_Reference_Process_Status_Title { get; set; }
        public int? Impp_Reference_Process_Status_Value { get; set; }

        public int? Impp_Project_Physical_Progress { get; set; }
        public int? Impp_Project_Time_Progress { get; set; }
    }
    public class TM_Improgress_Projects_Research_ViewModel
    {
        [Key]
        public int Impp_Id { get; set; }
        public DateTime Impp_Create_Date { get; set; }
        public string Impp_Creator_User_Id_Fk { get; set; }
        public int Impp_Creator_Dep_Id_Fk { get; set; }
        public string Impp_Project_Subject { get; set; }
        public string Impp_Project_Descriptions { get; set; }
        public string Impp_Requester_User_Id_Fk { get; set; }
        public int Impp_Requester_Dep_Id_Fk { get; set; }
        public string Impp_Reason_Of_Project { get; set; }
        public DateTime? Impp_Project_Start_Date { get; set; }
        public string Impp_Project_Start_Date_Text { get; set; }
        public DateTime? Impp_Project_End_Date { get; set; }
        public string Impp_Project_End_Date_Text { get; set; }
        public int Impp_Project_Status { get; set; }
        public string Impp_Project_Actions { get; set; }
        public string Impp_Project_Creator_Full_Name { get; set; }
        public string Impp_Project_Requester_Full_Name { get; set; }
        public int Impp_Priority { get; set; }
        public int Impp_Score { get; set; }
        public int Impp_Number { get; set; }
        public string Impp_Problem { get; set; }
        public int? Impp_Type { get; set; }
        public string Impp_Last_Edit_User_Id_Fk { get; set; }
        public DateTime? Impp_Last_Edit_Date { get; set; }
        public bool Impp_Deleted { get; set; }
        public string Impp_LastEdit_User_FullName { get; set; }
        public string Impp_Worker_User_Id_Fk { get; set; }
        public string Impp_Editor_User_Id_Fk { get; set; }
        public DateTime? Impp_Needed_Do_Date { get; set; }
        public string Impp_Needed_Do_Date_Text { get; set; }
        public DateTime? Impp_Needed_Down_Date { get; set; }
        public string Impp_Needed_Down_Date_Text { get; set; }

        public string Impp_Worker_User_Id_Fk_Full_Name { get; set; }

        public string Impp_Editor_User_Id_Fk_Full_Name { get; set; }


    }
    public class TM_Improgress_Projects_History_viewModel
    {
        [Key]
        public int ImppH_Id { get; set; }
        public int Impp_Id { get; set; }
        public string Impp_Project_Subject { get; set; }
        public string ImppH_Comment { get; set; }
    }
    public class TM_Improgress_Projects_Research_History_viewModel
    {
        [Key]
        public int ImppH_Id { get; set; }
        public int Impp_Id { get; set; }
        public string Impp_Project_Subject { get; set; }
        public string ImppH_Comment { get; set; }
    }
    public class TM_Protest_Attachments_List_Query_ViewModel

    {
        public List<TM_Protest_Attachments_Query> TM_Protest_Attachments_List_Query_All { get; set; }

    }
    public class TM_Protest_Query
    {
        [Key]
        public string ResponsibleFullName { get; set; }
        public string UserFullName { get; set; }
        public string MainReason { get; set; }
        public string SecondaryReason { get; set; }
        public int Pro_ID { get; set; }
        public string Pro_Customer_Code { get; set; }
        public string Pro_Customer_FullName { get; set; }
        public string Pro_Connector_FullName { get; set; }
        public DateTime? Pro_Create_Date { get; set; }
        public string Pro_Customer_Mobile { get; set; }
        public string Pro_Tracking_Number { get; set; }
        public string Pro_Body { get; set; }
        public string Pro_Status { get; set; }
        public DateTime? Pro_Closing_Date { get; set; }
        public string Pro_Order_Number { get; set; }
        public string Pro_Purchase_Number { get; set; }
        public string Pro_Sales_Expert_Name { get; set; }
        public string Pro_Purchasing_Expert_Name { get; set; }
        public string Pro_Channel { get; set; }
        public string Pro_Behavioral_Index { get; set; }
        public string Pro_Risk { get; set; }
        public string Pro_Reproducibility { get; set; }
        public string Pro_Response_Time { get; set; }
        public string Pro_Department_Related { get; set; }
        public string Pro_Answer_Relevant_Unit { get; set; }
        public string Pro_Description { get; set; }
        public string Pro_Type_Damage { get; set; }
        public decimal Pro_Amount_Damage { get; set; }
        public string Pro_Guilty_Unit { get; set; }
        public string Pro_Guilty_person { get; set; }
        public string Pro_Final_Result { get; set; }
        public string Pro_Preventive_Action { get; set; }
        public string Pro_Corrective_Action { get; set; }
        public string Pro_Compensatory { get; set; }
        public int Pro_Customer_CLV { get; set; }
        public string Pro_Customer_Grading { get; set; }
        public DateTime? Pro_Date_First_Purchase { get; set; }
        public DateTime? Pro_Date_Last_Invoice { get; set; }
        public long Pro_Account_Balance { get; set; }
        public long Pro_Annual_Customer_Purchases { get; set; }
        public string Pro_Reason_Return1 { get; set; }
        public string Pro_Reason_Return2 { get; set; }
        public long Pro_Total_Amount_Invoice { get; set; }
        public long Pro_Net_Return_Payment { get; set; }
        public long Pro_Return_Weight { get; set; }
        public string Pro_Alternative_Invoice_Number { get; set; }
        public string Pro_Payment_Request_Number { get; set; }
        public string Pro_Supplier_Name { get; set; }
        public string Pro_License_Creator { get; set; }
        public long Pro_Return_Amount_Supplier { get; set; }
        public long Pro_Amount_Total_Inventory { get; set; }
        public long Pro_Balance_Amount_Commercial { get; set; }
        public long Pro_Inventory_Amount_Hamiran_Stores { get; set; }
        public long Pro_Company_Shipping_Cost { get; set; }
        public string Pro_Carry { get; set; }
        public string Pro_Product_Destination { get; set; }
        public DateTime? Pro_Return_Date { get; set; }
        public string Pro_Return_Number_Sale { get; set; }
        public DateTime? Pro_License_Registration_Date { get; set; }
        public string Pro_Expert_Dealing_Sales_Return { get; set; }
        public string Pro_Invoice_Number { get; set; }
        public int Pro_Type { get; set; }
        public bool Pro_IsDeleted { get; set; }
        public long? Pro_Cost_Of_Expert { get; set; }
    }
    public class TM_Protest_ViewModel
    {
        [Key]
        public int Pro_ID { get; set; }
        public string Pro_Tracking_Number { get; set; }
        public string Pro_Customer_Code { get; set; }
        public string Pro_Customer_FullName { get; set; }
        public string Pro_Body { get; set; }
        public string ResponsibleFullName { get; set; }
        public DateTime Pro_Create_Date { get; set; }
        public string Pro_Status { get; set; }
        public DateTime? Pro_Closing_Date { get; set; }
        public string Pro_Channel { get; set; }
        public string MainReason { get; set; }
        public string SecondaryReason { get; set; }
        public string Pro_Department_Related { get; set; }
        public string Pro_Department_Related_ID { get; set; }
        public string UserFullName { get; set; }
        public int Pro_Type { get; set; }
        public string Pro_Return_Number_Sale { get; set; }
        public string Pro_Sales_Expert_Name { get; set; }
        public int? Act_Status_His { get; set; }
        public string ActHis_Result { get; set; }
        public bool Pro_IsDeleted { get; set; }
        public int? countofIssues { get; set; }

    }
    public class TM_Protest_ViewModel1
    {
        [Key]
        public long OrderID { get; set; }
        public string Number { get; set; }
        public string SaleExpert { get; set; }
        public string PurchaseExpert { get; set; }
        public string PurchaseNumber { get; set; }
    }
    public class List_Customer
    {
        public string Number { get; set; }
        public string FullName { get; set; }
    }
    public class List_order
    {
        public string Number { get; set; }
    }
    public class TM_Protest_ViewModel2
    {
        [Key]
        public long ReturnPermitID { get; set; }
        public string rpNumber { get; set; }
        public string cNumber { get; set; }
        public string cFullName { get; set; }
        public string rpDate { get; set; }
        public decimal? iNetPrice { get; set; }
        public string reasonreturn1 { get; set; }
        public string reasonreturn2 { get; set; }
        public string saleexport { get; set; }
        public string user { get; set; }
        public string iNumber { get; set; }
        public decimal EffectiveNetPrice { get; set; }
        public decimal Quantity { get; set; }
        public string Status { get; set; }
    }
    public class TM_Protest_ViewModel2Query
    {
        [Key]
        public long ReturnPermitID { get; set; }
        public string rpNumber { get; set; }
        public string cNumber { get; set; }
        public string cFullName { get; set; }
        public string rpDate { get; set; }
        public decimal? iNetPrice { get; set; }
        public string iNetPriceStr { get; set; }
        public string reasonreturn1 { get; set; }
        public string reasonreturn2 { get; set; }
        public string saleexport { get; set; }
        public string user { get; set; }
        public string iNumber { get; set; }
        public decimal EffectiveNetPrice { get; set; }
        public string EffectiveNetPriceStr { get; set; }
        public decimal Quantity { get; set; }
        public string Status { get; set; }
    }
    public class TM_Protest_ViewModel3
    {
        [Key]
        public string productName { get; set; }
        public string unitname { get; set; }
        public decimal Quantity { get; set; }
        public decimal Fee { get; set; }
        public decimal EffectiveNetPrice { get; set; }
        public string Description { get; set; }
    }
    public class TM_Protest_ViewModel3Query
    {
        [Key]
        public string productName { get; set; }
        public string unitname { get; set; }
        public decimal Quantity { get; set; }
        public decimal Fee { get; set; }
        public string FeeStr { get; set; }
        public decimal EffectiveNetPrice { get; set; }
        public string EffectiveNetPriceStr { get; set; }
        public string Description { get; set; }
    }
    public class TM_Protest_Create_Edit_ViewModel
    {
        [Key]
        public int Pro_ID { get; set; }
        public string Pro_Customer_Code { get; set; }
        public string Pro_Customer_FullName { get; set; }
        public string Pro_Connector_FullName { get; set; }
        public DateTime? Pro_Create_Date { get; set; }
        public string Pro_Customer_Mobile { get; set; }
        public string Pro_Tracking_Number { get; set; }
        public string Pro_Body { get; set; }
        public string Pro_Responsible { get; set; }
        public string Pro_Status { get; set; }
        public DateTime? Pro_Closing_Date { get; set; }
        public string Pro_Closing_Date_Text { get; set; }
        public string Pro_Order_Number { get; set; }
        public string Pro_Purchase_Number { get; set; }
        public string Pro_Sales_Expert_Name { get; set; }
        public string Pro_Purchasing_Expert_Name { get; set; }
        public string Pro_Channel { get; set; }
        public string Pro_Behavioral_Index { get; set; }
        public int Pro_Main_Reason { get; set; }
        public int Pro_Secondary_Reason { get; set; }
        public string Pro_Risk { get; set; }
        public string Pro_Reproducibility { get; set; }
        public string Pro_Response_Time { get; set; }
        public string Pro_Department_Related { get; set; }
        public string Pro_Department_Related_ID { get; set; }
        public string Pro_Answer_Relevant_Unit { get; set; }
        public string Pro_Description { get; set; }
        public string Pro_Type_Damage { get; set; }
        public decimal Pro_Amount_Damage { get; set; }
        public string Pro_Guilty_Unit { get; set; }
        public string Pro_Guilty_Unit_ID { get; set; }
        public string Pro_Guilty_person { get; set; }
        public string Pro_Guilty_person_ID { get; set; }
        public string Pro_Final_Result { get; set; }
        public string Pro_Preventive_Action { get; set; }
        public string Pro_Corrective_Action { get; set; }
        public string Pro_Compensatory { get; set; }
        public int Pro_Customer_CLV { get; set; }
        public string Pro_Customer_Grading { get; set; }
        public DateTime? Pro_Date_First_Purchase { get; set; }
        public string Pro_Date_First_Purchase_Text { get; set; }
        public DateTime? Pro_Date_Last_Invoice { get; set; }
        public string Pro_Date_Last_Invoice_Text { get; set; }
        public long Pro_Account_Balance { get; set; }
        public long Pro_Annual_Customer_Purchases { get; set; }
        public string Pro_Reason_Return1 { get; set; }
        public string Pro_Reason_Return2 { get; set; }
        public long Pro_Total_Amount_Invoice { get; set; }
        public long Pro_Net_Return_Payment { get; set; }
        public long Pro_Return_Weight { get; set; }
        public string Pro_Alternative_Invoice_Number { get; set; }
        public string Pro_Payment_Request_Number { get; set; }
        public string Pro_Supplier_Name { get; set; }
        public string Pro_License_Creator { get; set; }
        public long Pro_Return_Amount_Supplier { get; set; }
        public long Pro_Amount_Total_Inventory { get; set; }
        public long Pro_Balance_Amount_Commercial { get; set; }
        public long Pro_Inventory_Amount_Hamiran_Stores { get; set; }
        public string Pro_User_Id_Fk { get; set; }
        public long Pro_Company_Shipping_Cost { get; set; }
        public string Pro_Carry { get; set; }
        public string Pro_Product_Destination { get; set; }
        public DateTime? Pro_Return_Date { get; set; }
        public string Pro_Return_Date_Text { get; set; }
        public string Pro_Return_Number_Sale { get; set; }
        public DateTime? Pro_License_Registration_Date { get; set; }
        public string Pro_License_Registration_Date_Text { get; set; }
        public string Pro_Expert_Dealing_Sales_Return { get; set; }
        public string Pro_Invoice_Number { get; set; }
        public int Pro_Type { get; set; }
        public string ProH_Reason { get; set; }
        public bool Pro_IsDeleted { get; set; }
        public long? Pro_Cost_Of_Expert { get; set; }
    }
    public class TM_Request_For_Movement_ViewModel

    {
        [Key]
        public int Mov_Id { get; set; }
        public DateTime Mov_Request_Date { get; set; }
        public string Mov_Requester_User_Id_Fk { get; set; }
        public string Mov_Movement_Type { get; set; }
        public int Mov_Vehicle_Type { get; set; }
        public int Mov_Vehicle_Owner_Type { get; set; }
        public string Mov_Freight_Name { get; set; }
        public string Mov_From_Origin { get; set; }
        public string Mov_To_Destination { get; set; }
        public string Mov_Sender_Name { get; set; }
        public string Mov_Request_Reason { get; set; }
        public string Mov_Driver_Name { get; set; }
        public string Mov_Driver_Manager_Name { get; set; }
        public string Mov_Driver_National_Code { get; set; }
        public string Mov_Vehicle_No { get; set; }
        public string Mov_Tel_No { get; set; }
        public DateTime? Mov_Enter_Date { get; set; }
        public string Mov_Enter_Date_Text { get; set; }
        public DateTime? Mov_Exit_Date { get; set; }
        public string Mov_Exit_Date_Text { get; set; }
        public int Mov_Driver_Needed { get; set; }
        public int Mov_Movement_Cost { get; set; }
        public string Mov_User_Full_Name { get; set; }
        public DateTime? Mov_Request_Time { get; set; }
        public string Mov_Request_Time_Text { get; set; }
        public DateTime? Mov_Offer_Time { get; set; }
        public string Mov_Offer_Time_Text { get; set; }
        public DateTime? Mov_Real_Prepair_Time { get; set; }
        public string Mov_Real_Prepair_Time_Text { get; set; }
        public int Mov_Status { get; set; }
        public string Mov_Request_Answer { get; set; }
        public bool Mov_IsDeleted { get; set; }

    }
    public class TM_Request_For_Movement_ViewModel_pagging
    {
        public List<TM_Request_For_Movement_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }




    public class TM_All_Calls_ViewModel
    {
        [Key]
        public int ACal_Id { get; set; }
        public DateTime ACal_Date { get; set; }
        public string ACal_User_Id_Fk { get; set; }
        public string ACal_Subject { get; set; }
        public int ACal_Status { get; set; }
        public int ACal_Type { get; set; }
        public DateTime? ACal_Do_Date { get; set; }
        public string ACal_Do_Date_Text { get; set; }
        public string ACal_Related_Table_Name { get; set; }
        public int? ACal_Form_Code { get; set; }
        public int? ACal_Related_Id_Fk { get; set; }
        public int? ACal_Duration { get; set; }
        public int ACal_Sms_Reminder { get; set; }
        public DateTime? ACal_Reminder_Time { get; set; }
        public string ACal_Reminder_Time_Text { get; set; }
        public string ACal_Desc { get; set; }
        public string Mov_User_First_Name { get; set; }
        public string Mov_User_Last_Name { get; set; }
        public string ACal_Opposite_Party { get; set; }
    }

    public class TM_All_Meetings_ViewModel

    {
        [Key]
        public int AMeet_Id { get; set; }
        public DateTime AMeet_Date { get; set; }
        public string AMeet_User_Id_Fk { get; set; }
        public string AMeet_Subject { get; set; }
        public int AMeet_Status { get; set; }
        public int AMeet_Type { get; set; }
        public DateTime? AMeet_Do_Date { get; set; }
        public string AMeet_Do_Date_Text { get; set; }
        public string AMeet_Duration { get; set; }
        public string AMeet_Persons_In_Meeting_Ids { get; set; }
        public string AMeet_Persons_In_Meeting_Names { get; set; }
        public string AMeet_Location { get; set; }
        public DateTime? AMeet_Reminder_Time { get; set; }
        public string AMeet_Reminder_Time_Text { get; set; }
        public string AMeet_Sms_Reminder { get; set; }
        public string AMeet_Desc { get; set; }
        public string AMeet_Related_Table_Name { get; set; }
        public int? AMeet_Realted_Id_Fk { get; set; }
        public int? AMeet_Form_Code { get; set; }
        public string Mov_User_First_Name { get; set; }
        public string Mov_User_Last_Name { get; set; }

    }
    public class TM_Customer_Validation_Create_Edit_ViewModel
    {
        [Key]
        public int Cv_ID { get; set; }
        public int Cv_Customer_Type { get; set; }
        public string Cv_Account_Number { get; set; }
        public string Cv_Bank_Name { get; set; }
        public string Cv_Bank_Branch_Code { get; set; }
        public string Cv_Settlement_Method_Customer { get; set; }
        public decimal Cv_Purchase_Amount { get; set; }
        public string Cv_Tel { get; set; }
        public string Cv_Mobile { get; set; }
        public string Cv_Requester_Internal_Tel { get; set; }
        public int Cv_Type { get; set; }
        public string Cv_Customer_Code { get; set; }
        public string Cv_Customer_FullName { get; set; }
        public string Cv_Branch { get; set; }
        public string Cv_Area { get; set; }
        public string Cv_Credit_Expert { get; set; }
        public string Cv_Requesting_Expert { get; set; }
        public DateTime? Cv_Receiving_Request_Date { get; set; }
        public string Cv_Receiving_Request_Date_Text { get; set; }
        public DateTime? Cv_Issue_Date { get; set; }
        public string Cv_Issue_Date_Text { get; set; }
        public DateTime? Cv_Initial_Review_Date { get; set; }
        public string Cv_Initial_Review_Date_Text { get; set; }
        public DateTime? Cv_Result_Announcement_Date { get; set; }
        public string Cv_Result_Announcement_Date_Text { get; set; }
        public string Cv_Validation_Method { get; set; }
        public string Cv_Personality { get; set; }
        public string Cv_Field_Activity { get; set; }
        public int Cv_Established_Year { get; set; }
        public string Cv_National_ID { get; set; }
        public DateTime? Cv_First_Purchase_Date { get; set; }
        public string Cv_First_Purchase_Date_Text { get; set; }
        public DateTime? Cv_Last_Purchase_Date { get; set; }
        public string Cv_Last_Purchase_Date_Text { get; set; }
        public int Cv_Number_Purchases { get; set; }
        public string Cv_Settlement_Delay_AverageTime { get; set; }
        public decimal Cv_Total_Purchase_Amount_So_Far { get; set; }
        public string Cv_Management_Name { get; set; }
        public string Cv_National_Code { get; set; }
        public string Cv_Management_Tel { get; set; }
        public string Cv_Factory_Address { get; set; }
        public string Cv_Factory_Tel { get; set; }
        public string Cv_Factory_Address2 { get; set; }
        public string Cv_Factory_Tel2 { get; set; }
        public string Cv_Factory_Address3 { get; set; }
        public string Cv_Factory_Tel3 { get; set; }
        public string Cv_CentralOffice_Address { get; set; }
        public string Cv_CentralOffice_Tel { get; set; }
        public string Cv_EMail { get; set; }
        public string Cv_WebSite { get; set; }
        public string Cv_Venue_Meeting { get; set; }
        public string Cv_Factory_Area { get; set; }
        public string Cv_Office_Area { get; set; }
        public int Cv_Number_Staff { get; set; }
        public string Cv_Number_Type_LineDevices { get; set; }
        public string Cv_CentralOffice_Owned { get; set; }
        public string Cv_Factory_Owned { get; set; }
        public string Cv_Description { get; set; }
        public string Cv_Report_Meeting { get; set; }
        public decimal Cv_Amount_Registered_Capital_Company { get; set; }
        public string Cv_Amount_Registered_Capital_Company_Text { get; set; }
        public string Cv_Inquiry_Status { get; set; }
        public string Cv_Account_Inquiry { get; set; }
        public decimal Cv_First_Roof { get; set; }
        public decimal Cv_Second_Roof { get; set; }
        public string Cv_Comment_Roof { get; set; }
        public string Cv_Payment_Method_Customer { get; set; }
        public string Cv_Credit_Visiting_Expert { get; set; }
        public string Cv_Credit_Visiting_Expert_View { get; set; }
        public DateTime? Cv_Credit_Visiting_Expert_Date { get; set; }
        public string Cv_Credit_Visiting_Expert_Date_Text { get; set; }
        public string Cv_Sales_Manager { get; set; }
        public string Cv_Sales_Manager_View { get; set; }
        public DateTime? Cv_Sales_Manager_Date { get; set; }
        public string Cv_Sales_Manager_Date_Text { get; set; }
        public string Cv_Supervisor_Credits { get; set; }
        public string Cv_Supervisor_Credits_View { get; set; }
        public DateTime? Cv_Supervisor_Credits_Date { get; set; }
        public string Cv_Supervisor_Credits_Date_Text { get; set; }
        public string Cv_Manager_Credits { get; set; }
        public string Cv_Manager_Credits_View { get; set; }
        public DateTime? Cv_Manager_Credits_Date { get; set; }
        public string Cv_Manager_Credits_Date_Text { get; set; }
        public decimal Cv_Overall_Credit_Company { get; set; }
        public string Cv_Amount_Credit_Determined_Credit_Unit { get; set; }
        public string Cv_Chairman_Board_Directors_View { get; set; }
        public DateTime? Cv_Chairman_Board_Directors_Date { get; set; }
        public string Cv_Chairman_Board_Directors_Date_Text { get; set; }
        public string Cv_Appellate_Unit { get; set; }
        public DateTime? Cv_Appellate_Date { get; set; }
        public string Cv_Appellate_Date_Text { get; set; }
        public string Cv_Appellate_Chairman_Board_Directors_View { get; set; }
        public DateTime? Cv_Appellate_Chairman_Board_Directors_Date { get; set; }
        public string Cv_Appellate_Chairman_Board_Directors_Date_Text { get; set; }
        public string Cv_User_Id_Fk { get; set; }
        public string persons { get; set; }
        public string companies { get; set; }
        public string devices { get; set; }

        public string Cv_Personality_Text { get; set; }
        public bool Cv_IsDeleted { get; set; }
        public int Cv_Status { get; set; }
        public string address { get; set; }
        public string tels { get; set; }
        public decimal Cv_Credit_Amount { get; set; }
        public int Cv_Settle_Metod_Credit { get; set; }
        public bool Cv_RahkaranUpdate { get; set; }
        public DateTime? Cv_RahkaranUpdateDate { get; set; }
        public string AccountInquirys { get; set; }
        public string Cv_Requester_Description { get; set; }
        public string Cv_Signer_Names { get; set; }
        public byte[] RowVersion { get; set; }
    }
    public class TM_Customer_Validation_ViewModel
    {
        [Key]
        [Display(Name = "شناسه")]
        public int Cv_ID { get; set; }
        [Display(Name = "نام مشتری")]
        public string Cv_Customer_FullName { get; set; }
        [Display(Name = "نوع مشتری")]
        public int Cv_Customer_Type { get; set; }
        [Display(Name = "کد مشتری")]
        public string Cv_Customer_Code { get; set; }
        [Display(Name = "کارشناس اعتبارات")]
        public string CreditExpertFullName { get; set; }
        [Display(Name = "کارشناس درخواست کننده")]
        public string RequestingExpertFullName { get; set; }
        [Display(Name = "تاریخ دریافت درخواست")]
        public DateTime? Cv_Receiving_Request_Date { get; set; }
        [Display(Name = "تاریخ تنظیم")]
        public DateTime? Cv_Issue_Date { get; set; }
        [Display(Name = "تاریخ بررسی اولیه")]
        public DateTime? Cv_Initial_Review_Date { get; set; }
        [Display(Name = "تاریخ اعلام نتیجه")]
        public DateTime? Cv_Result_Announcement_Date { get; set; }
        [Display(Name = "روش اعتبارسنجی")]
        public string Cv_Validation_Method { get; set; }
        [Display(Name = "کاربر ثبت کننده")]
        public string UserFullName { get; set; }
        public string Cv_Credit_Visiting_Expert { get; set; }
        public string Cv_Sales_Manager { get; set; }
        public string Cv_Supervisor_Credits { get; set; }
        public string Cv_Manager_Credits { get; set; }
        [Display(Name = "وضعیت")]
        public int Cv_Status { get; set; }
        public string Cv_Credit_Visiting_Expert_View { get; set; }
        public string Cv_Sales_Manager_View { get; set; }
        public string Cv_Supervisor_Credits_View { get; set; }
        public string Cv_Manager_Credits_View { get; set; }
        [Display(Name = "میزان اعتبار")]
        public decimal Cv_Credit_Amount { get; set; }
        [Display(Name = "نحوه تسویه")]
        public string CVS_Title { get; set; }
        [Display(Name = "تاریخ ثبت در راهکاران")]
        public DateTime? Cv_RahkaranUpdateDate { get; set; }
        [Display(Name = "تاریخ آخرین تغییرات")]
        public DateTime? Cv_LastModification_Date { get; set; }

    }
    public class TM_Customer_Validation_ViewModel1
    {
        [Key]
        public string codeofcustomer { get; set; }
        public string customerfullname { get; set; }
        public string mindate { get; set; }
        public string maxdate { get; set; }
        public int? countofinvoice { get; set; }
        public decimal? totalprice { get; set; }
    }
    public class TM_Customer_Validation_ViewModel3
    {
        [Key]
        public decimal? Price { get; set; }
    }
    public class TM_Customer_Validation_ViewModel1_Query
    {
        [Key]
        public string codeofcustomer { get; set; }
        public string customerfullname { get; set; }
        public string mindate { get; set; }
        public string maxdate { get; set; }
        public int? countofinvoice { get; set; }
        public decimal? totalprice { get; set; }
        public string totalpriceStr { get; set; }
    }
    public class TM_Customer_Validation_ViewModel2
    {
        [Key]
        public decimal? FirstLimit { get; set; }
        public decimal? SecondLimit { get; set; }
        public string Comments { get; set; }
    }
    public class TM_Customer_Validation_ViewModel2_Query
    {
        [Key]
        public decimal? FirstLimit { get; set; }
        public string FirstLimitStr { get; set; }
        public decimal? SecondLimit { get; set; }
        public string SecondLimitStr { get; set; }
        public string Comments { get; set; }
    }
    public class List_Branch
    {
        public string Title { get; set; }
    }
    public class List_Area
    {
        public string Name { get; set; }
    }
    public class TM_Customer_Validation_Attachments_List_Query_ViewModel

    {
        public List<TM_Customer_Validation_Attachments_Query> TM_Customer_Validation_Attachments_List_Query_All { get; set; }

    }
    public class TM_Customer_Validation_Party_ViewModel
    {
        [Key]
        public string Cvp_FullName { get; set; }
        public string Cvp_Post { get; set; }
        public string Cvp_Tel { get; set; }
    }
    public class TM_Customer_Validation_Device_ViewModel
    {
        [Key]
        public string Cvd_Name { get; set; }
        public int Cvd_Count { get; set; }
    }

    public class TM_Campaign_ViewModel
    {
        [Key]
        public int Camp_Id { get; set; }
        public DateTime Camp_Date { get; set; }
        public string Camp_User_Id_Fk { get; set; }
        public string Camp_Title { get; set; }
        public string Camp_Related_Table_Name { get; set; }
        public int? Camp_Related_Id_Fk { get; set; }
        public DateTime? Camp_Start_Date { get; set; }
        public string Camp_Start_Date_Text { get; set; }
        public DateTime? Camp_End_Date { get; set; }
        public string Camp_End_Date_Text { get; set; }
        public int Camp_Type { get; set; }
        public int Camp_Status { get; set; }
        public string Camp_Desc { get; set; }

    }

    public class TM_Edications_Books_ViewModel

    {
        [Key]
        public int Edu_Book_Id { get; set; }
        public DateTime Edu_Book_Create_Date { get; set; }
        public string Edu_Book_User_Id_Fk { get; set; }
        public string Edu_Book_Name { get; set; }
        public string Edu_Book_Writer { get; set; }
        public string Edu_Book_Goal { get; set; }
        public string Edu_Book_Descriptions { get; set; }
        public string Part_Name { get; set; }
        [Display(Name = "نوع کتاب")]

        public int? Edu_Book_Type { get; set; }


        [Display(Name = "قالب کتاب")]
        public int? Edu_Book_Format { get; set; }
        public string Edu_Book_Index_Title { get; set; }
        public string Edu_Book_Index_Description { get; set; }
        public string Edu_Book_Index_Cases { get; set; }
        public int Edu_Book_Count { get; set; }
        public int Edu_Book_Indexes { get; set; }
        public string Edu_Book_Select_Indexes { get; set; }
        public string Edu_Book_Select_Indexes_Text { get; set; }
        public string Edu_Book_translator { get; set; }
        public string Edu_Book_Publications { get; set; }
        public string Edu_Book_Publications_Year { get; set; }
        public string Edu_Book_Publications_Edition { get; set; }
        public string Edu_Book_Time_Of_Print { get; set; }
        public string Edu_Book_Descriptions_Html_Text { get; set; }
    }

    public class TM_Educations_Courses_ViewModel

    {
        [Key]
        public int Edu_Course_Id { get; set; }
        public DateTime Edu_Course_Create_Date { get; set; }
        public string Edu_Course_User_Id_Fk { get; set; }
        public string Edu_Course_Title { get; set; }
        public string Edu_Course_Teacher { get; set; }
        public string Edu_Course_Goal { get; set; }
        public string Edu_Course_Descriptions { get; set; }
        public string Part_Name { get; set; }
        public string User_FullName { get; set; }
        public bool Edu_IsDeleted { get; set; }
    }
    public class TM_JobGrading_Definition_ViewModel
    {
        [Key]
        public int jgdId { get; set; }
        public int? jgdFactorsnumber { get; set; }
        public int? jgdLevelsnumber { get; set; }
        public int? jgdPlentynumber { get; set; }
    }
    public class TM_JobGrading_Factors_ViewModel
    {
        [Key]
        public int jgfID { get; set; }
        public string jgfTitle { get; set; }
    }
    public class TM_JobGrading_Levels_ViewModel
    {
        [Key]
        public int jglID { get; set; }
        public int? jglJGFRef { get; set; }
        public string jglTitle { get; set; }
        public string jglDefinition { get; set; }
    }
    public class TM_JobGrading_Plenty_ViewModel
    {
        [Key]
        public int jgpID { get; set; }
        public string jgpTitle { get; set; }
        public string jgpDefinition { get; set; }
    }
    public class TM_JobGrading_ViewModel
    {
        [Key]
        public int level { get; set; }
        public int job { get; set; }
        public int plenty { get; set; }
        public int factor { get; set; }
    }
    public class TM_JobGrading_Query
    {
        [Key]
        public int Job_ID { get; set; }
        public string Job_Title { get; set; }
        public int score { get; set; }
        public string JGPR_Title { get; set; }
    }

    public class TM_JobGrading_Report_Query
    {
        [Key]
        public string Dep_Title { get; set; }
        public string JGF_Title { get; set; }
        public string JGL_Title { get; set; }
        public string JGL_Definition { get; set; }
        public string JGP_Title { get; set; }
        public string JGP_Definition { get; set; }
        public int JGS_Score { get; set; }
        public DateTime? JG_CreateDate { get; set; }
        public string JS_User_FullName { get; set; }
    }


   
    public class TM_Request_For_Meeting_Item_ViewModel
    {
        [Key]
        public string ReqMItem_Referred_Name { get; set; }
        public string ReqMItem_Referred_Id { get; set; }
        public string ReqMItem_Mobile { get; set; }
        public string ReqMItem_Unit_Name { get; set; }
    }

    public class TM_Request_Meeting_Attachments_List_Query_ViewModel

    {
        public List<TM_Request_Meeting_Attachments_Query> TM_Request_Meeting_Attachments_List_Query_All { get; set; }

    }

    public class TM_Request_Complaint_Attachments_List_Query_ViewModel

    {
        public List<TM_Request_Complaint_Attachments_Query> TM_Request_Complaint_Attachments_List_Query_All { get; set; }

    }
    public class EQTestView
    {
        [Key]
        public string Title { get; set; }
        public decimal Value { get; set; }
        public string FullName { get; set; }
        public string Test_Date { get; set; }
    }
    //public class EQTestView
    //{
    //    [Key]
    //    public string EQT_self_expression_Title { get; set; }
    //    public double EQT_self_expression_Value { get; set; }
    //    public string EQT_realism_Title { get; set; }
    //    public double EQT_realism_Value { get; set; }
    //    public string EQT_self_awareness_Title { get; set; }
    //    public double EQT_self_awareness_Value { get; set; }
    //    public string EQT_self_actualization_Title { get; set; }
    //    public double EQT_self_actualization_Value { get; set; }
    //    public string EQT_optimism_Title { get; set; }
    //    public double EQT_optimism_Value { get; set; }
    //    public string EQT_happiness_Title { get; set; }
    //    public double EQT_happiness_Value { get; set; }
    //    public string EQT_Tolerating_mental_stress_Title { get; set; }
    //    public double EQT_Tolerating_mental_stress_Value { get; set; }
    //    public string EQT_Impulse_control_Title { get; set; }
    //    public double EQT_Impulse_control_Value { get; set; }
    //    public string EQT_flexibility_Title { get; set; }
    //    public double EQT_flexibility_Value { get; set; }
    //    public string EQT_responsibility_Title { get; set; }
    //    public double EQT_responsibility_Value { get; set; }
    //    public string EQT_freedom_Title { get; set; }
    //    public double EQT_freedom_Value { get; set; }
    //    public string EQT_Self_esteem_Title { get; set; }
    //    public double EQT_Self_esteem_Value { get; set; }
    //    public string EQT_Problem_Solving_Title { get; set; }
    //    public double EQT_Problem_Solving_Value { get; set; }
    //    public string EQT_Sympathy_Title { get; set; }
    //    public double EQT_Sympathy_Value { get; set; }
    //    public string EQT_interpersonal_relationships_Title { get; set; }
    //    public double EQT_interpersonal_relationships_Value { get; set; }
    //    public string EQT_Total_Title { get; set; }
    //    public double EQT_Total_Value { get; set; }
    //}
    public class NeoTestView
    {
        [Key]
        public string Title { get; set; }
        public double Value { get; set; }
        public string F_Name { get; set; }
        public string L_Name { get; set; }
        public string Code { get; set; }
        public string Test_Date { get; set; }
    }
    public class E_EQTest_Query_ViewModel
    {
        public List<E_EQTest_Query> E_EQTest_List_Query_All { get; set; }
    }
    public class E_NeoTest_Query_ViewModel
    {
        public List<E_NeoTest_Query> E_NeoTest_List_Query_All { get; set; }
    }



    public class TM_Adver_Social_Content_ViewModel
    {
        [Key]
        public int ATxt_Id { get; set; }
        public DateTime ATxt_Date { get; set; }
        public string ATxt_User_Id_Fk { get; set; }
        public int ATxt_No { get; set; }
        public string ATxt_Subject { get; set; }
        public string ATxt_Content_Description { get; set; }
        public DateTime? ATxt_Show_Date { get; set; }
        public string ATxt_Show_Date_Text { get; set; }
        public string ATxt_Show_Time { get; set; }
        public string ATxt_Show_Time_Text { get; set; }
        public string ATxt_Show_Place { get; set; }
        public string ATxt_Hashtag { get; set; }
        public string ATxt_Description { get; set; }
        public int ATxt_Status { get; set; }
        public string Creator_Full_Name { get; set; }
        public string ActHis_Result { get; set; }



    }
    public class TM_Adver_Website_Content_ViewModel
    {
        [Key]
        public int ATxt_Id { get; set; }
        public DateTime ATxt_Date { get; set; }
        public string ATxt_User_Id_Fk { get; set; }
        public int ATxt_No { get; set; }
        public string ATxt_Subject { get; set; }
        public string ATxt_Content_Description { get; set; }
        public DateTime? ATxt_Show_Date { get; set; }
        public string ATxt_Show_Date_Text { get; set; }
        public string ATxt_Show_Time { get; set; }
        public string ATxt_Show_Time_Text { get; set; }
        public string ATxt_Show_Place { get; set; }
        public string ATxt_Hashtag { get; set; }
        public string ATxt_Description { get; set; }
        public int ATxt_Status { get; set; }
        public string Creator_Full_Name { get; set; }
        public string ActHis_Result { get; set; }
        public bool ATxt_IsDeleted { get; set; }


    }
    public class TM_Request_For_Validation_ViewModel
    {
        [Key]
        public int ReqVal_Id { get; set; }
        public string ReqVal_Customer_FullName { get; set; }
        public string ReqVal_Account_Number { get; set; }
        public string ReqVal_Bank_Name { get; set; }
        public string ReqVal_Branch_Code { get; set; }
        public string ReqVal_National_Code { get; set; }
        public string ReqVal_Settlement_Method_Customer { get; set; }
        public decimal ReqVal_Purchase_Amount { get; set; }
        public string ReqVal_Connector_Name { get; set; }
        public string ReqVal_Connector_Post { get; set; }
        public string ReqVal_Factory_Address { get; set; }
        public string ReqVal_Office_Address { get; set; }
        public string ReqVal_Tel { get; set; }
        public string ReqVal_Mobile { get; set; }
        public string ReqVal_Requester_User_Id_Fk { get; set; }
        public string ReqVal_Requester_User_FullName { get; set; }
        public DateTime ReqVal_Date { get; set; }
        public string ReqVal_Requester_Internal_Tel { get; set; }
        public string ReqVal_Type { get; set; }
    }
    public class TM_Request_For_Validation_Query
    {
        [Key]
        public int ReqVal_Id { get; set; }
        public string ReqVal_Customer_FullName { get; set; }
        public string ReqVal_Account_Number { get; set; }
        public string ReqVal_Bank_Name { get; set; }
        public string ReqVal_Branch_Code { get; set; }
        public string ReqVal_National_Code { get; set; }
        public string ReqVal_Settlement_Method_Customer { get; set; }
        public decimal ReqVal_Purchase_Amount { get; set; }
        public string ReqVal_Connector_Name { get; set; }
        public string ReqVal_Connector_Post { get; set; }
        public string ReqVal_Factory_Address { get; set; }
        public string ReqVal_Office_Address { get; set; }
        public string ReqVal_Tel { get; set; }
        public string ReqVal_Mobile { get; set; }
        public string ReqVal_Requester_User_Id_Fk { get; set; }
        public string ReqVal_Requester_User_FullName { get; set; }
        public DateTime ReqVal_Date { get; set; }
        public string ReqVal_Requester_Internal_Tel { get; set; }
        public string ReqVal_Type { get; set; }
    }
    public class TM_Request_For_Validation_Create_Edit_ViewModel
    {
        [Key]
        public int ReqVal_Id { get; set; }
        public string ReqVal_Customer_FullName { get; set; }
        public string ReqVal_Account_Number { get; set; }
        public string ReqVal_Bank_Name { get; set; }
        public string ReqVal_Branch_Code { get; set; }
        public string ReqVal_National_Code { get; set; }
        public string ReqVal_Settlement_Method_Customer { get; set; }
        public decimal ReqVal_Purchase_Amount { get; set; }
        public string ReqVal_Connector_Name { get; set; }
        public string ReqVal_Connector_Post { get; set; }
        public string ReqVal_Factory_Address { get; set; }
        public string ReqVal_Office_Address { get; set; }
        public string ReqVal_Tel { get; set; }
        public string ReqVal_Mobile { get; set; }
        public string ReqVal_Requester_User_Id_Fk { get; set; }
        public string ReqVal_Requester_User_FullName { get; set; }
        public DateTime ReqVal_Date { get; set; }
        public string ReqVal_Date_Text { get; set; }
        public string ReqVal_Requester_Internal_Tel { get; set; }
        public string ReqVal_Type { get; set; }

    }


    public class TM_Request_For_Transfer_ViewModel
    {
        [Key]
        public int ReqPerTransfer_Id { get; set; }
        public DateTime ReqPerTransfer_Requester_Date { get; set; }
        public string ReqPerTransfer_Requester_User_Id_Fk { get; set; }
        public string ReqPerTransfer_Requester_User_FullName { get; set; }
        public string ReqPerTransfer_Source_Unit_Name { get; set; }
        public string ReqPerTransfer_Manager_Name { get; set; }
        public string ReqPerTransfer_Post_Title { get; set; }
        public string ReqPerTransfer_Work_Experience { get; set; }
        public string ReqPerTransfer_Requester_Reason { get; set; }
        public string ReqPerTransfer_Destination_Unit_Name { get; set; }
        public string ReqPerTransfer_Prt_Id { get; set; }
        public string ReqPerTransfer_Prt_FullName { get; set; }
        public string ReqPerTransfer_Prt_Code { get; set; }
        public string ReqPerTransfer_Prt_EducationDegree { get; set; }
        public string ReqPerTransfer_Prt_EducationField { get; set; }
        public string ReqPerTransfer_Prt_Skill { get; set; }
        public string ReqPerTransfer_Description { get; set; }
        public int ReqPerTransfer_Status { get; set; }
        public string ReqPerTransfer_Result { get; set; }

        public string Trs_Creator_User_Id_Fk { get; set; }
        public string Trs_Creator_User_Text_Fk { get; set; }
        public string Trs_Status_Reason { get; set; }
        public int? Act_Status_His { get; set; }
        public string ActHis_Result { get; set; }
        public string Act_User_Worker_History_Full_Name { get; set; }
        public string ActHis_Worker_User_Id_Fk { get; set; }

        public string Requester_Fisrt_Name { get; set; }
        public string Requester_Last_Name { get; set; }

        public string His_Requester_Fisrt_Name { get; set; }
        public string His_Requester_Last_Name { get; set; }
        public bool ReqPerTransfer_IsDeleted { get; set; }
    }
    public class TM_Request_For_Transfer_Query
    {
        [Key]
        public int ReqPerTransfer_Id { get; set; }
        public DateTime ReqPerTransfer_Requester_Date { get; set; }
        public string ReqPerTransfer_Requester_User_Id_Fk { get; set; }
        public string ReqPerTransfer_Requester_User_FullName { get; set; }
        public string ReqPerTransfer_Source_Unit_Name { get; set; }
        public string ReqPerTransfer_Manager_Name { get; set; }
        public string ReqPerTransfer_Post_Title { get; set; }
        public string ReqPerTransfer_Work_Experience { get; set; }
        public string ReqPerTransfer_Requester_Reason { get; set; }
        public string ReqPerTransfer_Destination_Unit_Name { get; set; }
        public string ReqPerTransfer_Prt_Id { get; set; }
        public string ReqPerTransfer_Prt_FullName { get; set; }
        public string ReqPerTransfer_Prt_Code { get; set; }
        public string ReqPerTransfer_Prt_EducationDegree { get; set; }
        public string ReqPerTransfer_Prt_EducationField { get; set; }
        public string ReqPerTransfer_Prt_Skill { get; set; }
        public string ReqPerTransfer_Description { get; set; }
        public int ReqPerTransfer_Status { get; set; }
        public string ReqPerTransfer_Result { get; set; }

        //public string Trs_Creator_User_Id_Fk { get; set; }
        //public string Trs_Creator_User_Text_Fk { get; set; }
        //public string Trs_Status_Reason { get; set; }
        public int? Act_Status_His { get; set; }
        public string ActHis_Result { get; set; }
        //public string Act_User_Worker_History_Full_Name { get; set; }
        public string ActHis_Worker_User_Id_Fk { get; set; }
        //public string User_Full_Name { get; set; }
        //public string Creator_Full_Name { get; set; } 

        public string Requester_Fisrt_Name { get; set; }
        public string Requester_Last_Name { get; set; }

        public string His_User_First_Name { get; set; }
        public string His_User_Last_Name { get; set; }

    }
    public class TM_Request_For_Transfer_Query2
    {
        [Key]
        public int ReqPerTransfer_Id { get; set; }
        public DateTime ReqPerTransfer_Requester_Date { get; set; }
        public string ReqPerTransfer_Requester_User_Id_Fk { get; set; }
        public string ReqPerTransfer_Requester_User_FullName { get; set; }
        public string ReqPerTransfer_Source_Unit_Name { get; set; }
        public string ReqPerTransfer_Manager_Name { get; set; }
        public string ReqPerTransfer_Post_Title { get; set; }
        public string ReqPerTransfer_Work_Experience { get; set; }
        public string ReqPerTransfer_Requester_Reason { get; set; }
        public string ReqPerTransfer_Destination_Unit_Name { get; set; }
        public string ReqPerTransfer_Prt_Id { get; set; }
        public string ReqPerTransfer_Prt_FullName { get; set; }
        public string ReqPerTransfer_Prt_Code { get; set; }
        public string ReqPerTransfer_Prt_EducationDegree { get; set; }
        public string ReqPerTransfer_Prt_EducationField { get; set; }
        public string ReqPerTransfer_Prt_Skill { get; set; }
        public string ReqPerTransfer_Description { get; set; }
        public int ReqPerTransfer_Status { get; set; }
        public string ReqPerTransfer_Result { get; set; }



    }
    public class TM_Request_For_Transfer_Create_Edit_ViewModel
    {
        [Key]
        public int ReqPerTransfer_Id { get; set; }
        public DateTime ReqPerTransfer_Requester_Date { get; set; }
        public string ReqPerTransfer_Requester_Date_Text { get; set; }
        public string ReqPerTransfer_Requester_User_Id_Fk { get; set; }
        public string ReqPerTransfer_Requester_User_FullName { get; set; }
        public string ReqPerTransfer_Source_Unit_Name { get; set; }
        public string ReqPerTransfer_Manager_Name { get; set; }
        public string ReqPerTransfer_Post_Title { get; set; }
        public string ReqPerTransfer_Work_Experience { get; set; }
        public string ReqPerTransfer_Requester_Reason { get; set; }
        public string ReqPerTransfer_Destination_Unit_Name { get; set; }
        public string ReqPerTransfer_Prt_Id { get; set; }
        public string ReqPerTransfer_Prt_Code { get; set; }
        public string ReqPerTransfer_Prt_EducationDegree { get; set; }
        public string ReqPerTransfer_Prt_EducationField { get; set; }
        public string ReqPerTransfer_Prt_Skill { get; set; }
        public string ReqPerTransfer_Description { get; set; }
        public int ReqPerTransfer_Status { get; set; }
        public string ReqPerTransfer_Result { get; set; }
        public bool ReqPerTransfer_IsDeleted { get; set; }
    }

    public class TM_Store_Material_Type_ViewModel
    {
        [Key]
        public int SIMT_Id { get; set; }
        public DateTime SIMT_Date { get; set; }
        public string SIMT_User_Id_Fk { get; set; }
        public string SIMT_Material_Type_Name { get; set; }
        public string SIMT_Units { get; set; }
        public string SIMT_Dimentions { get; set; }
        public string SIMT_Desc { get; set; }



    }
    public class TM_Store_Stock_Names_ViewModel
    {
        [Key]
        public int SSN_Id { get; set; }
        public DateTime SSN_Date { get; set; }
        public string SSN_User_Id_Fk { get; set; }
        public string SSN_Name { get; set; }
        public string SSN_Desc { get; set; }
    }

    public class TM_Store_Input_Output_Products_ViewModel
    {
        [Key]
        public int SIOP_Id { get; set; }
        public DateTime SIOP_Date { get; set; }
        public string SIOP_User_Id_Fk { get; set; }
        public string UserFullName { get; set; }
        public int SIOP_No { get; set; }
        public int SIOP_Rah_No { get; set; }
        public string SIOP_Product_Name_Rah { get; set; }
        public int SIOP_Product_Type_Id_Fk { get; set; }
        public string SIMT_Material_Type_Name { get; set; }
        public int SIOP_Store_Id_Fk { get; set; }
        public string StoreName { get; set; }
        public string SIOP_Location_In_Stock { get; set; }
        public int SIOP_Type_Cutting_Fabric { get; set; }
        public string SIOP_Rah_Store_Code { get; set; }
        public int SIOP_Input_Output_Type { get; set; }
        public int SIOP_Product_Id_In_Rah_Store_Fk { get; set; }
        public string SIOP_Desc { get; set; }
        public decimal SIOP_Weight { get; set; }
        public int SIOP_Count { get; set; }
        public string SIOP_Dimention_Value1 { get; set; }
        public string SIOP_Dimention_Title1 { get; set; }
        public string SIOP_Dimention_Value2 { get; set; }
        public string SIOP_Dimention_Title2 { get; set; }
        public string SIOP_Dimention_Value3 { get; set; }
        public string SIOP_Dimention_Title3 { get; set; }
        public string SIOP_Dimention_Value4 { get; set; }
        public string SIOP_Dimention_Title4 { get; set; }
        public string SIOP_Dimention_Value5 { get; set; }
        public string SIOP_Dimention_Title5 { get; set; }
        public string SIOP_Dimention_Value6 { get; set; }
        public string SIOP_Dimention_Title6 { get; set; }
        public bool SIOP_Reservation { get; set; }
        public bool SIOP_Return { get; set; }
    }
    public class TM_Hamiran_Wikipedia_ViewModel

    {

        [Key]
        public int HWiki_Id { get; set; }
        public DateTime HWiki_Create_Date { get; set; }
        public string HWiki_User_Id_Fk { get; set; }
        public string HWiki_Subject { get; set; }
        public string HWiki_Body { get; set; }
        public string HWiki_Hashtag { get; set; }





    }

    public class TM_Request_Credit_Celling_ViewModel

    {
        [Key]
        public int RCCell_Id { get; set; }
        public DateTime RCCell_Create_Date { get; set; }
        public string RCCell_User_Id_Fk { get; set; }
        public string RCCell_Customer_Name { get; set; }
        public int? RCCell_Customer_Id_Fk { get; set; }
        [DisplayFormat(DataFormatString = "{0:0}", ApplyFormatInEditMode = true)]
        public Decimal RCCell_Price { get; set; }
        public DateTime RCCell_Needed_Date { get; set; }
        public string RCCell_Needed_Date_Text { get; set; }
        public int RCCell_Status { get; set; }
        public string RCCell_Requester_User_Id_Fk { get; set; }
        public string RCCell_Desc { get; set; }
        public string RCCell_Requester_Full_Name { get; set; }

        public string RCCell_Qutation_No { get; set; }
        public DateTime? RCCell_Requester_OK_Date { get; set; }
        public string RCCell_Requester_OK_Date_Text { get; set; }
        public int RCCell_Requester_OK_Status { get; set; }
        public int RCCell_Calculated_Minus_Date { get; set; }
        public bool RCCell_IsDeleted { get; set; }
    }


    public class Request_For_LC_CellList_ViewModel

    {
        [Key]
        public int RLCC_Id { get; set; }
        public DateTime RLCC_Create_Date { get; set; }
        public string RLCC_User_Id_Fk { get; set; }
        public string RLCC_First_Name { get; set; }
        public string RLCC_Last_Name { get; set; }
        public string RLCC_Company_name { get; set; }
        [DisplayFormat(DataFormatString = "{0:0}", ApplyFormatInEditMode = true)]
        public Decimal RLCC_Price { get; set; }
        public string RLCC_Qutation_No { get; set; }
        public int RLCC_Qutation_Id_Fk { get; set; }
        public int RLCC_Status { get; set; }
        public string RLCC_Desc { get; set; }
        public string RLCC_Requester_FullName { get; set; }
        public string RLCC_Check_Result { get; set; }
        public int RLCC_Type { get; set; }
        public DateTime? RLCC_Due_Date { get; set; }
        public DateTime? RLCC_Deposit_Date { get; set; }
        public string RLCC_Due_Date_Text { get; set; }
        public string RLCC_Deposit_Date_Text { get; set; }
        public string RLCC_Openig_Bank { get; set; }
        public string RLCC_Employing_Bank { get; set; }
    }




    //public class TM_Request_Complaint_From_Employee_ViewModel

    //{
    //    [Key]
    //    public int Complaint_Id { get; set; }
    //    public DateTime Complaint_Create_Date { get; set; }
    //    public string Complaint_User_Id_Fk { get; set; }
    //    public string Complaint_From_User_Id_Fk { get; set; }
    //    public string Complaint_User_Post { get; set; }
    //    public int Complaint_Reason { get; set; }
    //    public string Complaint_Body { get; set; }
    //    public string Complaint_Desc { get; set; }
    //}

    //public class TM_Request_Merit_For_Employee_ViewModel

    //{
    //    [Key]
    //    public int Merit_Id { get; set; }
    //    public DateTime Merit_Create_Date { get; set; }
    //    public string Merit_User_Id_Fk { get; set; }
    //    public string Merit_From_User_Id_Fk { get; set; }
    //    public string Merit_User_Post { get; set; }
    //    public int Merit_Reason { get; set; }
    //    public string Merit_Body { get; set; }
    //    public string Merit_Desc { get; set; }
    //}
    public class TM_Request_Merit_ViewModel
    {
        [Key]
        public int Merit_Id { get; set; }
        public DateTime Merit_Create_Date { get; set; }
        public string Merit_User_Id_Fk { get; set; }
        public string UserName { get; set; }
        public string Merit_From_User_Id_Fk { get; set; }
        public string FromUserName { get; set; }
        public string Merit_User_Post { get; set; }
        public int Merit_Reason { get; set; }
        public string Merit_Body { get; set; }
        public string Merit_Desc { get; set; }
        public int Merit_Status { get; set; }
        public string Merit_Result { get; set; }
    }
    public class TM_Request_Complaint_ViewModel
    {
        [Key]
        public int Complaint_Id { get; set; }
        public DateTime Complaint_Create_Date { get; set; }
        public string Complaint_User_Id_Fk { get; set; }
        public string UserName { get; set; }
        public string Complaint_From_User_Id_Fk { get; set; }
        public string FromUserName { get; set; }
        public string Complaint_User_Post { get; set; }
        public int Complaint_Reason { get; set; }
        public string Complaint_Body { get; set; }
        public string Complaint_Desc { get; set; }
        public int? Complaint_Status { get; set; }
        public string Complaint_Result { get; set; }
        public bool Complaint_Deleted { get; set; }
    }
    public class TM_Request_Complaint_ViewModel_pagging
    {
        public List<TM_Request_Complaint_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    public class TM_Bussiness_Model_All_ViewModel
    {
        [Key]
        public int BussModel_Id { get; set; }
        public DateTime BussModel_Date { get; set; }
        public string BussModel_User_Id_Fk { get; set; }
        public string BussModel_Title { get; set; }
        public string BussModel_Desc { get; set; }
        public int BussModel_Type { get; set; }
        public int BussModel_Section_No { get; set; }
        public string BussModel_Saver_FullName { get; set; }
        public string Part_Name { get; set; }
        public string BussModel_Owner_User_Id_Fk { get; set; }
        public string BussModel_Owner_FullName { get; set; }
        public string BussModel_Text1 { get; set; }
        public string BussModel_Text2 { get; set; }
        public string BussModel_Text3 { get; set; }
        public string BussModel_Text4 { get; set; }
        public string BussModel_Text5 { get; set; }
        public bool BussModel_IsDeleted { get; set; }

    }
    public class TM_AllCompany_ViewModel
    {
        [Key]
        public int Company_ID { get; set; }
        public string Company_Name { get; set; }
        public DateTime Company_CreateDate { get; set; }
        public string Company_Creator_User_Id_Fk { get; set; }
        public string Company_User_FullName { get; set; }
        public int Chart_Id_FK { get; set; }
        public bool Company_IsCeo { get; set; }
        public bool Company_IsBoardOfDirectors { get; set; }
    }
    public class TM_AllBranch_ViewModel
    {
        [Key]
        public int Branch_ID { get; set; }
        public string Branch_Name { get; set; }
        public int Company_Id_FK { get; set; }
        public string Company_Name { get; set; }
        public int? Parent_Id_FK { get; set; }
        public string ParentBranch_Name { get; set; }
        public DateTime Branch_CreateDate { get; set; }
        public string Branch_Creator_User_Id_Fk { get; set; }
        public string Branch_User_FullName { get; set; }
        public int Chart_Id_FK { get; set; }
    }
    public class TM_AllOffice_ViewModel
    {
        [Key]
        public int Office_ID { get; set; }
        public string Office_Name { get; set; }
        public int Branch_Id_FK { get; set; }
        public string Branch_Name { get; set; }
        public int Company_Id_FK { get; set; }
        public string Company_Name { get; set; }
        public int? Parent_Id_FK { get; set; }
        public string ParentOffice_Name { get; set; }
        public DateTime Office_CreateDate { get; set; }
        public string Office_Creator_User_Id_Fk { get; set; }
        public string Office_User_FullName { get; set; }
        public int Chart_Id_FK { get; set; }
    }
    public class TM_AllPart_ViewModel
    {
        [Key]
        public int Part_ID { get; set; }
        public string Part_Name { get; set; }
        public int Office_Id_FK { get; set; }
        public string Office_Name { get; set; }
        public int Branch_Id_FK { get; set; }
        public string Branch_Name { get; set; }
        public int Company_Id_FK { get; set; }
        public string Company_Name { get; set; }
        public int? Parent_Id_FK { get; set; }
        public string ParentPart_Name { get; set; }
        public DateTime Part_CreateDate { get; set; }
        public string Part_Creator_User_Id_Fk { get; set; }
        public string Part_User_FullName { get; set; }
        public int Chart_Id_FK { get; set; }
    }
    public class TM_AllPost_ViewModel
    {
        [Key]
        public int Post_ID { get; set; }
        public string Post_Name { get; set; }
        public int Part_Id_FK { get; set; }
        public string Part_Name { get; set; }
        public int Office_Id_FK { get; set; }
        public string Office_Name { get; set; }
        public int Branch_Id_FK { get; set; }
        public string Branch_Name { get; set; }
        public int Company_Id_FK { get; set; }
        public string Company_Name { get; set; }
        public int? Parent_Id_FK { get; set; }
        public string ParentPost_Name { get; set; }
        public DateTime Post_CreateDate { get; set; }
        public string Post_Creator_User_Id_Fk { get; set; }
        public string Post_User_FullName { get; set; }
        public int Chart_Id_FK { get; set; }
    }
    public class TM_AllJobs_ViewModel
    {
        [Key]
        public int Job_ID { get; set; }
        public string Job_Title { get; set; }
        public int Part_Id_Fk { get; set; }
        public string Part_Name { get; set; }
        public int Office_Id_FK { get; set; }
        public string Office_Name { get; set; }
        public int Branch_Id_Fk { get; set; }
        public string Branch_Name { get; set; }
        public int Company_Id_Fk { get; set; }
        public string Company_Name { get; set; }
        public int Post_Id_Fk { get; set; }
        public string Post_Name { get; set; }
        public int? Parent_Id_FK { get; set; }
        public string ParentJob_Name { get; set; }
        public string Job_Full_Name { get; set; }
        public DateTime Job_CreateDate { get; set; }
        public string Job_Creator_User_Id_Fk { get; set; }
        public string Job_User_FullName { get; set; }
        public bool Job_IsHeader { get; set; }
    }
    public class TM_Store_Products_Count_ViewModel
    {
        [Key]
        public int SIOP_Product_Id_In_Rah_Store_Fk { get; set; }
        public string SIOP_Rah_Store_Code { get; set; }
        public string SIOP_Product_Name_Rah { get; set; }
        public int SIOP_Product_Type_Id_Fk { get; set; }
        public string SIMT_Material_Type_Name { get; set; }
        public int SIOP_Store_Id_Fk { get; set; }
        public string Store_Name { get; set; }
        public string SIOP_Dimention_Value1 { get; set; }
        public string SIOP_Dimention_Title1 { get; set; }
        public string SIOP_Dimention_Value2 { get; set; }
        public string SIOP_Dimention_Title2 { get; set; }
        public string SIOP_Dimention_Value3 { get; set; }
        public string SIOP_Dimention_Title3 { get; set; }
        public string SIOP_Dimention_Value4 { get; set; }
        public string SIOP_Dimention_Title4 { get; set; }
        public string SIOP_Dimention_Value5 { get; set; }
        public string SIOP_Dimention_Title5 { get; set; }
        public string SIOP_Dimention_Value6 { get; set; }
        public string SIOP_Dimention_Title6 { get; set; }
        public int Product_Count_Free { get; set; }
        public int Product_Count_Reservation { get; set; }
    }
    public class InventoryVoucher_ViewModel
    {
        [Key]
        public long InventoryVoucherID { get; set; }
        public string Number { get; set; }
        public string VoucherName { get; set; }
        public long StoreID { get; set; }
        public string StoreName { get; set; }
        public string BaseType { get; set; }
        public string Base { get; set; }
        public long PartID { get; set; }
        public string PartCode { get; set; }
        public string PartName { get; set; }
        public string UnitName { get; set; }
        public decimal Quantity { get; set; }
        public string StatusItem { get; set; }
        public string DescriptionItem { get; set; }
    }
    public class InventoryVoucherout_ViewModel
    {
        [Key]
        public long InventoryVoucherID { get; set; }
        public string Number { get; set; }
        public string VoucherName { get; set; }
        public long StoreID { get; set; }
        public string StoreName { get; set; }
        public string BaseType { get; set; }
        public string Base { get; set; }
        public long PartID { get; set; }
        public string PartCode { get; set; }
        public string PartName { get; set; }
        public string UnitName { get; set; }
        public decimal Quantity { get; set; }
        public string StatusItem { get; set; }
        public string DescriptionItem { get; set; }
        public string OrderNumber { get; set; }
    }

    public class TM_Reference_Table_ViewModel
    {
        [Key]
        public int RT_Id { get; set; }
        public DateTime RT_Create_Date { get; set; }
        public string RT_Create_User_Id { get; set; }
        public string RT_Name { get; set; }
        public string RT_Subject { get; set; }
        public string RT_Body { get; set; }
        public string RT_Description { get; set; }
        public int RT_Status { get; set; }
        public int RT_Type { get; set; }
        public DateTime? RT_Date1 { get; set; }
        public string RT_Date1_Text { get; set; }
        public DateTime? RT_Date2 { get; set; }
        public string RT_Date2_Text { get; set; }
        public string RT_Text1 { get; set; }
        public string RT_Text2 { get; set; }
        public int RT_Select1 { get; set; }
        public int RT_Select2 { get; set; }
        public string RT_Saver_FullName { get; set; }

    }
    public class Employee_ViewModel
    {
        [Key]
        public long PartyID { get; set; }
        public string Code { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName { get; set; }
        public string NationalID { get; set; }
        public string Mobile { get; set; }
        public int? PE_DepID { get; set; }
        public string Job_Full_Name { get; set; }
        public string PE_UserID { get; set; }
    }

    public class Supplier_ViewModel
    {
        [Key]
        public long PartyID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName { get; set; }
        public string NationalID { get; set; }
        public string Mobile { get; set; }
        public string SupplierNumber { get; set; }
        public string SupplierType { get; set; }
        public string Description { get; set; }
        public int? PS_Status { get; set; }
        public DateTime? PS_CreateDate { get; set; }
        public string User_FullName { get; set; }
        public string CategoryName { get; set; }
        public string PS_Discription { get; set; }
    }

    public class Agent_ViewModel
    {
        [Key]
        public long PartyID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName { get; set; }
        public string NationalID { get; set; }
        public string Mobile { get; set; }
    }
    public class User_ViewModel
    {
        [Key]
        public long PartyID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName { get; set; }
        public string NationalID { get; set; }
        public string Mobile { get; set; }
    }

    public class TM_Party_Main_ViewModel
    {
        [Key]
        public int Prt_Id { get; set; }
        public int Prt_P_C { get; set; }
        public int Prt_Type { get; set; }
        public int Prt_Gender { get; set; }
        public string Prt_First_Name { get; set; }
        public string Prt_Last_Name { get; set; }
        public string Prt_Company_Name { get; set; }
        public string Prt_Person_NationalID { get; set; }
        public string Prt_Company_NationalID { get; set; }
        public string Prt_Nationality { get; set; }
        public string Prt_Religion { get; set; }
        public string Prt_IDNumber { get; set; }
        public string Prt_IDSerial { get; set; }
        public string Prt_FatherName { get; set; }
        public int Prt_BirthPlace_Id_Fk { get; set; }
        public DateTime? Prt_BirthDate { get; set; }
        public DateTime? Prt_IssuanceDate { get; set; }
        public int Prt_IssuancePlace_Id_Fk { get; set; }
        public string Prt_LastModifier_User_Id_Fk { get; set; }
        public DateTime Prt_LastModificationDate { get; set; }
        public string Prt_Mobile_Tel { get; set; }
        public string Prt_Main_Tel { get; set; }
        public string Prt_Office_Tel { get; set; }
        public string Prt_Factory_Tel { get; set; }
        public string Prt_Internal_Tel { get; set; }
        public string Prt_Fax_Tel { get; set; }
        public string Prt_Email { get; set; }
        public string Prt_WebSite { get; set; }
        public int Prt_Post { get; set; }
        public string Prt_Post_Title { get; set; }
        public int Prt_Last_Status { get; set; }
        public int Prt_Industry_Id_Fk { get; set; }
        public int Prt_Sub_Industry_Id_Fk { get; set; }
        public string Prt_Request_Product_Name { get; set; }
        public string Prt_Request_Product_Type { get; set; }
        public int Prt_Country_Id_Fk { get; set; }
        public string Prt_Country_Name { get; set; }
        public int Prt_State_Id_Fk { get; set; }
        public string Prt_State_Name { get; set; }
        public int Prt_City_Id_Fk { get; set; }
        public string Prt_City_Name { get; set; }
        public int Prt_Area_Id_Fk { get; set; }
        public string Prt_PostCode { get; set; }
        public string Prt_Address { get; set; }
        public string Prt_Description { get; set; }
        public string Prt_Creator_User_Id_Fk { get; set; }
        public long Prt_By_User_Id_Fk { get; set; }
        public DateTime? Prt_Create_Date { get; set; }
        public string persons { get; set; }
        public string Campains { get; set; }
        public string tels { get; set; }
        public string Address { get; set; }
        public int? Act_Status_His { get; set; }
        public string ActHis_Result { get; set; }
        public string Act_User_Worker_History_Full_Name { get; set; }
        public string ActHis_Worker_User_Id_Fk { get; set; }
        //public string Prt_Show_Name { get; set; }  
        public string Prt_User_First_Name { get; set; }
        public string Prt_User_Last_Name { get; set; }

        public string Branch_Name { get; set; }
        public string List_Tel { get; set; }
        public string Foll_Expert_Full_Name { get; set; }
        public string Foll_Result { get; set; }
        public int? Foll_Status { get; set; }
        public int? Foll_Area_Code { get; set; }
        public int? Foll_Area_Id { get; set; }
        public int? Prt_Call_In_Out { get; set; }
        public string Prt_Request_Part { get; set; }

    }
    public class Party_Agent_ViewModel
    {
        [Key]
        public int Prt_Type { get; set; }
        public string Prt_Last_Name { get; set; }
        public string Prt_Post_Title { get; set; }
        public string Prt_Main_Tel { get; set; }
        public string Prt_Person_NationalID { get; set; }

        public string prt_BirthDate { get; set; }
        public string Prt_Education { get; set; }
        public string Prt_Marital_Status { get; set; }



        public string Prt_Description { get; set; }
    }
    public class Party_Campain_ViewModel
    {
        [Key]
        public int PCA_Type { get; set; }
        public string PCA_Reference_Table_Name { get; set; }
        public int PCA_Reference_Id_Fk { get; set; }
        public string PCA_Type_Title { get; set; }
        public string PCA_Reference_Title { get; set; }
        public int? PCA_Area_ID_Fk { get; set; }
        public string PCA_Area_Name { get; set; }
    }
    public class List_Party
    {
        public long PartyID { get; set; }
        public string FullName { get; set; }
    }

    public class TM_AllCountry_ViewModel
    {
        [Key]
        public int Country_ID { get; set; }
        public string Country_Name { get; set; }
        public DateTime Country_CreateDate { get; set; }
        public string Country_Creator_User_Id_Fk { get; set; }
        public string Country_User_FullName { get; set; }
    }
    public class TM_AllState_ViewModel
    {
        [Key]
        public int State_ID { get; set; }
        public string State_Name { get; set; }
        public DateTime State_CreateDate { get; set; }
        public string State_Creator_User_Id_Fk { get; set; }
        public string State_User_FullName { get; set; }
        public int Country_Id_FK { get; set; }
        public string Country_Name { get; set; }
    }
    public class TM_AllCity_ViewModel
    {
        [Key]
        public int City_ID { get; set; }
        public string City_Name { get; set; }
        public DateTime City_CreateDate { get; set; }
        public string City_Creator_User_Id_Fk { get; set; }
        public string City_User_FullName { get; set; }
        public int Country_Id_FK { get; set; }
        public string Country_Name { get; set; }
        public int State_Id_FK { get; set; }
        public string State_Name { get; set; }
        public string City_TelCode { get; set; }
    }
    public class TM_Industrial_Park_ViewModel
    {
        [Key]

        public int IP_ID { get; set; }
        public string IP_Name { get; set; }
        public int City_Id_FK { get; set; }
        public string City_Name { get; set; }
        public int State_Id_FK { get; set; }
        public string State_Name { get; set; }
        public int Country_Id_FK { get; set; }
        public string Country_Name { get; set; }
        public int? Parent_Id_FK { get; set; }
        public DateTime IP_CreateDate { get; set; }
        public string IP_Creator_User_Id_Fk { get; set; }
        public string IP_User_FullName { get; set; }
        public string ParentIP_Name { get; set; }
    }
    public class TM_AllArea_ViewModel
    {
        [Key]
        public int Area_ID { get; set; }
        public string Area_Name { get; set; }
        public int City_Id_FK { get; set; }
        public string City_Name { get; set; }
        public int State_Id_FK { get; set; }
        public string State_Name { get; set; }
        public int Country_Id_FK { get; set; }
        public string Country_Name { get; set; }
        public DateTime Area_CreateDate { get; set; }
        public string Area_Creator_User_Id_Fk { get; set; }
        public string Area_User_FullName { get; set; }
    }

    public class TM_AllParish_ViewModel
    {
        [Key]
        public int Parish_ID { get; set; }
        public string Parish_Name { get; set; }
        public int Area_Id_FK { get; set; }
        public string Area_Name { get; set; }
        public int City_Id_FK { get; set; }
        public string City_Name { get; set; }
        public int State_Id_FK { get; set; }
        public string State_Name { get; set; }
        public int Country_Id_FK { get; set; }
        public string Country_Name { get; set; }
        public DateTime Parish_CreateDate { get; set; }
        public string Parish_Creator_User_Id_Fk { get; set; }
        public string Parish_User_FullName { get; set; }
    }

    public class TM_AllStreet_ViewModel
    {
        [Key]
        public int Street_ID { get; set; }
        public string Street_Name { get; set; }
        public int Parish_Id_FK { get; set; }
        public string Parish_Name { get; set; }
        public int Area_Id_FK { get; set; }
        public string Area_Name { get; set; }
        public int City_Id_FK { get; set; }
        public string City_Name { get; set; }
        public int State_Id_FK { get; set; }
        public string State_Name { get; set; }
        public int Country_Id_FK { get; set; }
        public string Country_Name { get; set; }
        public DateTime Street_CreateDate { get; set; }
        public string Street_Creator_User_Id_Fk { get; set; }
        public string Street_User_FullName { get; set; }
        public int? Parent_Id_FK { get; set; }
        public string ParentStreet_Name { get; set; }
    }

    public class TM_AllAlley_ViewModel
    {
        [Key]
        public int Alley_ID { get; set; }
        public string Alley_Name { get; set; }
        public int Street_Id_FK { get; set; }
        public string Street_Name { get; set; }
        public int Parish_Id_FK { get; set; }
        public string Parish_Name { get; set; }
        public int Area_Id_FK { get; set; }
        public string Area_Name { get; set; }
        public int City_Id_FK { get; set; }
        public string City_Name { get; set; }
        public int State_Id_FK { get; set; }
        public string State_Name { get; set; }
        public int Country_Id_FK { get; set; }
        public string Country_Name { get; set; }
        public DateTime Alley_CreateDate { get; set; }
        public string Alley_Creator_User_Id_Fk { get; set; }
        public string Alley_User_FullName { get; set; }
        public int? Parent_Id_FK { get; set; }
        public string ParentAlley_Name { get; set; }
    }
    public class TM_AllIndustry_ViewModel
    {
        [Key]
        public int IndustryID { get; set; }
        public string IndustryName { get; set; }
        public DateTime? Industry_CreateDate { get; set; }
        public string Industry_Creator_User_Id_Fk { get; set; }
        public string Industry_User_FullName { get; set; }
        public int? ParentIndustryID { get; set; }
        public string ParentIndustry_Name { get; set; }
    }


    public class TM_Email_Attachments_List_Query_ViewModel

    {
        public List<TM_Email_Attachments_Query> TM_Email_Attachments_List_Query_All { get; set; }

    }

    public class Debit_ViewModel
    {
        [Key]
        public long Cus_id { get; set; }
        public string Cus_Code { get; set; }
        public string Cus_Name { get; set; }
        [Display(Name = "معوقات")]
        public decimal? Cus_All_Debits { get; set; }
        [Display(Name = "مطالبات کلی")]
        public decimal? Cus_All_Total_Debits { get; set; }
        [Display(Name = "معوقات کارشناس فروش فعلی")]
        public decimal? Cus_All_Current_Debits { get; set; }
        public string Cus_Tel { get; set; }
        public string Seller_Name { get; set; }
        public string Seller_Code { get; set; }
        public string Supervisor_Name { get; set; }
        public string Supervisor_Code { get; set; }
        public int? Debit_Status { get; set; }
        public DateTime? Debit_remined_customer_date { get; set; }
        public string Branch_Name { get; set; }


    }

    public class Debit_ViewModel2
    {
        [Key]
        public long Cus_id { get; set; }
        public string Cus_Code { get; set; }
        public string Cus_Name { get; set; }
        [Display(Name = "معوقات")]
        public decimal? Cus_All_Debits { get; set; }
        [Display(Name = "مطالبات کلی")]
        public decimal? Cus_All_Total_Debits { get; set; }
        [Display(Name = "معوقات کارشناس فروش فعلی")]
        public decimal? Cus_All_Current_Debits { get; set; }
        public string Cus_Tel { get; set; }
        public string Seller_Name { get; set; }
        public string Seller_Code { get; set; }
        public string Supervisor_Name { get; set; }
        public string Supervisor_Code { get; set; }
        public int? Debit_Status { get; set; }
        public DateTime? Debit_remined_customer_date { get; set; }
        public string Branch_Name { get; set; }
    }
    public class TM_Educations_Tests_ViewModel

    {
        [Key]
        public int Edu_Test_Id { get; set; }
        public DateTime Edu_Test_Create_Date { get; set; }
        public string Edu_Test_User_Id_Fk { get; set; }
        public string Edu_Test_Title { get; set; }
        public string Edu_Test_Goal { get; set; }
        public string Edu_Test_Descriptions { get; set; }
        public int Edu_Test_Time { get; set; }
        public string Part_Name { get; set; }
    }


    public class TM_Legal_Contract_Attachments_List_Query_ViewModel

    {
        public List<TM_Legal_Contract_Attachments_Query> TM_Legal_Contract_Attachments_List_Query_All { get; set; }

    }

    public class TM_Bussiness_Model_All_ViewModel2
    {
        public string Part_Name { get; set; }
        public string BussModel_Title { get; set; }
        public string BussModel_Desc { get; set; }
    }
    public class TM_Car_ViewModel
    {
        [Key]
        public int CarT_Id { get; set; }
        public int CarT_Car_Id_Fk { get; set; }
        public string Car_Name { get; set; }
        public string Car_Model_Name { get; set; }
        public string Car_Plaque { get; set; }
        public string Car_Color { get; set; }
        public string Car_Chassis_Number { get; set; }
        public string Car_Description { get; set; }
        public int Car_Status { get; set; }
        public string CarT_Transferee_Id { get; set; }
        public string Car_Transferee_FullName { get; set; }
        public string Car_Transferee_Job { get; set; }
        public string CarT_License_Number { get; set; }
        public int? CarT_License_Grade { get; set; }
        public DateTime? CarT_License_Expiration { get; set; }
        public string CarT_License_Expiration_Text { get; set; }
        public DateTime? CarT_Delivery_Date { get; set; }
        public string CarT_Delivery_Date_Text { get; set; }
        public string CarT_Creator_User_Id_Fk { get; set; }
        public string CarT_Creator_User_Name { get; set; }
        public DateTime CarT_CreateDate { get; set; }
        public bool CarT_IsDeleted { get; set; }
        public DateTime? CarT_Return_Date { get; set; }
        public string CarT_Return_Date_Text { get; set; }
    }
    public class TM_Car_ViewModel2
    {
        [Key]
        public int Car_Id { get; set; }
        public string Car_Name { get; set; }
        public int? Car_Model { get; set; }
        public string Car_Model_Name { get; set; }
        public string Car_Plaque { get; set; }
        public string Car_Color { get; set; }
        public string Car_Chassis_Number { get; set; }
        public string Car_Description { get; set; }
        public int Car_Status { get; set; }
        public string Car_Creator_User_Id_Fk { get; set; }
        public string Car_Creator_User_Name { get; set; }
        public DateTime Car_CreateDate { get; set; }
        public string Car_Code { get; set; }
        public bool Car_IsDeleted { get; set; }
    }
    public class TM_CarModel_ViewModel
    {
        [Key]
        public int Model_ID { get; set; }
        public string Model_Name { get; set; }
        public DateTime Model_CreateDate { get; set; }
        public string Model_Creator_User_Id_Fk { get; set; }
        public string Model_User_FullName { get; set; }
        public bool Model_IsDeleted { get; set; }
    }
    public class Party_Tel_ViewModel
    {
        public string Pt_Tel_Type { get; set; }
        public string Pt_Tel_Number { get; set; }
    }


    public class TM_Request_WebSite_ViewModel 

    {
        [Key]
        public int RGV_Id { get; set; }
        public DateTime RGV_Create_Date { get; set; }
        public string RGV_User_Id_Fk { get; set; }
        public string RGV_Subject { get; set; }
        public string RGV_Senario { get; set; }
        public string RGV_Parts { get; set; }
        public string RGV_Meaning { get; set; }
        public string RGV_Desc { get; set; }
        public int RGV_Status { get; set; }
        public string QRY_Requester_FullName { get; set; }
        public int RGV_Number_Day_Delivery { get; set; }
        public DateTime? RGV_Date_Delivery { get; set; }
        public string RGV_Date_Delivery_Text { get; set; }
        public DateTime? RGV_Needed_Date { get; set; }
        public string RGV_Needed_Date_Text { get; set; }
        public int RGV_Delivery_Channel { get; set; }
        public string RGV_Worker_ID { get; set; }
        public string RGV_Worker_Name { get; set; }
        public string RGV_Result_Review { get; set; }
        public bool RGV_IsDeleted { get; set; }
        public string RGV_Score { get; set; }
        public string RGV_Opinion { get; set; }
        public string RGV_Opinion_Moral { get; set; }
        public int? RGV_Type { get; set; }
        public string RGV_Sub_Type { get; set; } 
    }
    public class TM_Project_Needs_Task_ViewModel

    {
        [Key]
        public long Tchk_Id { get; set; }
        public long Tchk_Task_Id_Fk { get; set; }
        public string Tchk_Person_Need { get; set; }
        public string Tchk_Person_User_Id { get; set; }
        public string Tchk_Department_Need { get; set; }
        public string Tchk_Action1 { get; set; }
        public string Tchk_Action2 { get; set; }
        public string Tchk_Action3 { get; set; }
        public string Tchk_Action4 { get; set; }
        public string Tchk_Action5 { get; set; }
    }

    public class TM_Form_Name_ViewModel
    {
        [Key]
        public int Frmn_Id { get; set; }
        public DateTime Frmn_Create_Date { get; set; }
        public string Frmn_User_Id_Fk { get; set; }
        public string Frmn_Name { get; set; }
        public string Frmn_Table_Name { get; set; }
        public int? Frmn_Code { get; set; }
        public string Frmn_Controller_Name { get; set; }
        public string Frmn_Area_Name { get; set; }
        public int Frmn_Form_Index { get; set; }
        public string Frmn_Form_Description { get; set; }
        public string Frmn_Creator_FullName { get; set; }
        public string Frmn_Form_Title_Farsi { get; set; }
        public string Frmn_Section_Name { get; set; }
        public int Frmn_Form_Type { get; set; }
        public string Frmn_Form_Link { get; set; }
        public int Frmn_Is_Deleted { get; set; }


    }

    public class TM_Form_Field_Name_ViewModel
    {
        [Key]
        public int FFN_Id { get; set; }
        public DateTime FFN_Create_Date { get; set; }
        public string FFN_User_Id_Fk { get; set; }
        public int FFN_Form_Id_Fk { get; set; }
        public string FFN_Field_Name { get; set; }
        public string FFN_Field_Name_Farsi { get; set; }
        public int FFN_Field_Type_DB { get; set; }
        public string FFN_Field_Default_Value { get; set; }
        public string FFN_Field_Description { get; set; }
        public Boolean FFN_Is_Select { get; set; }
        public Boolean FFN_Is_Status { get; set; }
        public Boolean FFN_Is_Dynamic_Select { get; set; }
        public string FFN_Query_For_Dynamic_Select { get; set; }
        public int FFN_Priority { get; set; }
        public string FFN_Creator_FullName { get; set; }



    }

    public class TM_All_Form_Instructions_ViewModel

    {
        [Key]
        public int FrmIns_Id { get; set; }
        public DateTime FrmIns_Create_Date { get; set; }
        public string FrmIns_User_Id_Fk { get; set; }
        public int FrmIns_Form_Id_Fk { get; set; }
        public string FrmIns_Statement { get; set; }
        public int FrmIns_Priority { get; set; }
        public string FrmIns_Requester_FullName { get; set; }




    }
    public class List_Clue
    {
        public int Prt_Id { get; set; }
        public string Clue_Name { get; set; }
    }

    public class List_Kala
    {
        public string Code { get; set; }
        public string Name { get; set; }
    }
    public class TM_Installing_BandSawMachine_ViewModel
    {
        [Key]
        public int Ins_BSM_Id { get; set; }
        public string Ins_BSM_Customer_Id { get; set; }
        public string Ins_BSM_Customer_FullName { get; set; }
        public DateTime? Ins_BSM_CreateDate { get; set; }
        public string Ins_BSM_CreateDate_Text { get; set; }
        public string Ins_BSM_Creator_User_Id_Fk { get; set; }
        public string Ins_BSM_Creator_User_FullName { get; set; }
        public DateTime? Ins_BSM_PurchaseDate { get; set; }
        public string Ins_BSM_PurchaseDate_Text { get; set; }
        public DateTime? Ins_BSM_GuaranteeDate { get; set; }
        public string Ins_BSM_GuaranteeDate_Text { get; set; }
        public string Ins_BSM_GuaranteeItem { get; set; }
        public string Ins_BSM_SerialNumberDevice { get; set; }
        public string Ins_BSM_ModelDevice { get; set; }
        public string Ins_BSM_DeviceName { get; set; }
        public DateTime? Ins_BSM_InstallDate { get; set; }
        public string Ins_BSM_InstallDate_Text { get; set; }
        public string Ins_BSM_InstallResponsible { get; set; }
        public string Ins_BSM_InstallResponsible_FullName { get; set; }
        public int Ins_BSM_Country_Id_Fk { get; set; }
        public string Ins_BSM_Country_Name { get; set; }
        public int? Ins_BSM_State_Id_Fk { get; set; }
        public string Ins_BSM_State_Name { get; set; }
        public int? Ins_BSM_City_Id_Fk { get; set; }
        public string Ins_BSM_City_Name { get; set; }
        public int? Ins_BSM_Area_Id_Fk { get; set; }
        public string Ins_BSM_Area_Name { get; set; }
        public string Ins_BSM_InstallAddress { get; set; }
        public decimal? Ins_BSM_InstallWages { get; set; }
        public string Ins_BSM_Description { get; set; }
        public int Ins_BSM_Status { get; set; }
        public bool Ins_BSM_IsDeleted { get; set; }
        public string Ins_BSM_Tel { get; set; }
        public string Ins_BSM_OrderNumber { get; set; }
    }
    public class TM_DeviceModel_ViewModel
    {
        [Key]
        public int Model_ID { get; set; }
        public string Model_Code { get; set; }
        public string Model_Name { get; set; }
        public DateTime Model_CreateDate { get; set; }
        public string Model_Creator_User_Id_Fk { get; set; }
        public string Model_User_FullName { get; set; }
    }

    public class TM_Legal_Action_Archive_ViewModel
    {
        [Key]
        public int LAA_Id { get; set; }
        public DateTime? LAA_Create_Date { get; set; }
        public string LAA_Create_Date_text { get; set; }
        public string LAA_User_Id_Fk { get; set; }
        public int LAA_No { get; set; }
        public int LAA_Owner_Party_Id_Fk { get; set; }
        [DisplayFormat(DataFormatString = "{0:0}", ApplyFormatInEditMode = true)]
        public decimal LAA_Price { get; set; }
        public int LAA_Type { get; set; }
        public string LAA_Case_Desc { get; set; }
        public string LAA_Actions_Details { get; set; }
        public int LAA_Status { get; set; }
        public string LAA_Description { get; set; }
        public string LAA_Creator_Full_Name { get; set; }
        public string LAA_Owner_Party_FullName { get; set; }
        public int? LAA_Branch { get; set; }
        public string LAA_Branch_Name { get; set; }
        [DisplayFormat(DataFormatString = "{0:0}", ApplyFormatInEditMode = true)]
        public decimal? LAA_Damage_Received { get; set; }
        [DisplayFormat(DataFormatString = "{0:0}", ApplyFormatInEditMode = true)]
        public decimal? LAA_Temporary_Payment { get; set; }
        public string LAA_File_Reader { get; set; }
        [DisplayFormat(DataFormatString = "{0:0}", ApplyFormatInEditMode = true)]
        public decimal? LAA_Cost { get; set; }
        public string LAA_Defects { get; set; }
        public string LAA_Lawyer_ID_FK { get; set; }
        public string LAA_Lawyer_FullName { get; set; }
        public string LAA_Handling_Authority { get; set; }
        public bool LAA_IsDeleted { get; set; }
    }
    public class TM_Legal_Contract_Archive_ViewModel
    {
        [Key]
        public int LegalCA_Id { get; set; }
        public string LegalCA_Number { get; set; }
        public int LegalCA_Opponent_Type { get; set; }
        public long LegalCA_Opponent_Id_FK { get; set; }
        public string LegalCA_Opponent_FullName { get; set; }
        public string LegalCA_life { get; set; }
        public DateTime? LegalCA_StartDate { get; set; }
        public string LegalCA_StartDate_Text { get; set; }
        public DateTime? LegalCA_EndDate { get; set; }
        public string LegalCA_EndDate_Text { get; set; }
        public string LegalCA_Type { get; set; }
        public int LegalCA_Type_Id_FK { get; set; }
        public int LegalCA_Type_Number { get; set; }
        public int LegalCA_Type_Index { get; set; }
        public string LegalCA_Description { get; set; }
        public string LegalCA_HtmlDescription { get; set; }
        public string LegalCA_Description_Changes { get; set; }
        public bool LegalCA_IsDeleted { get; set; }
        public DateTime LegalCA_CreateDate { get; set; }
        public string LegalCA_Creator_User_Id_Fk { get; set; }
        public string LegalCA_Creator_User_FullName { get; set; }
    }
    public class TM_Legal_Contract_Archive_Attachments_List_Query_ViewModel

    {
        public List<TM_Legal_Contract_Archive_Attachments_Query> TM_Legal_Contract_Archive_Attachments_List_Query_All { get; set; }

    }
    public class TM_Services_BandSawMachine_ViewModel
    {
        [Key]
        public int Ser_BSM_Id { get; set; }
        public DateTime? Ser_BSM_CreateDate { get; set; }
        public string Ser_BSM_CreateDate_Text { get; set; }
        public string Ser_BSM_Creator_User_Id_Fk { get; set; }
        public string Ser_BSM_Creator_User_FullName { get; set; }
        public int Ser_BSM_Ins_Id_FK { get; set; }
        public string Ser_BSM_SerialNumberDevice { get; set; }
        public string Ser_BSM_ModelDevice { get; set; }
        public string Ser_BSM_DeviceName { get; set; }
        public int Ser_BSM_Country_Id_Fk { get; set; }
        public string Ser_BSM_Country_Name { get; set; }
        public int? Ser_BSM_State_Id_Fk { get; set; }
        public string Ser_BSM_State_Name { get; set; }
        public int? Ser_BSM_City_Id_Fk { get; set; }
        public string Ser_BSM_City_Name { get; set; }
        public int? Ser_BSM_Area_Id_Fk { get; set; }
        public string Ser_BSM_Area_Name { get; set; }
        public string Ser_BSM_InstallAddress { get; set; }
        public string Ser_BSM_ProblemDescription { get; set; }
        public DateTime? Ser_BSM_SendTechnicianDate { get; set; }
        public string Ser_BSM_SendTechnicianDate_Text { get; set; }
        public string Ser_BSM_Technician { get; set; }
        public string Ser_BSM_Technician_FullName { get; set; }
        public string Ser_BSM_ReportDescription { get; set; }
        public decimal? Ser_BSM_RepairWages { get; set; }
        public int Ser_BSM_Status { get; set; }
        public string Ser_BSM_SatisfactionSurveyDescription { get; set; }
        public DateTime? Ser_BSM_SatisfactionSurveyDate { get; set; }
        public string Ser_BSM_SatisfactionSurveyDate_Text { get; set; }
        public bool Ser_BSM_IsDeleted { get; set; }
        public string Pieces { get; set; }
        public string Ser_BSM_Customer_Id { get; set; }
        public string Ser_BSM_Customer_FullName { get; set; }
        public string Ser_BSM_Tel { get; set; }
        public string Ser_BSM_OrderNumber { get; set; }
        public bool Ser_BSM_WithoutInstalling { get; set; }

    }
    public class Service_Piece_ViewModel
    {
        public string Ser_Piece_Name { get; set; }
        public int Ser_Piece_Price { get; set; }
    }

    public class TM_Request_Cheque_No_Action_ViewModel
    {
        [Key]
        public int Che_Id { get; set; }
        public DateTime Che_Create_Date { get; set; }
        public string Che_User_Id_Fk { get; set; }
        public string Che_Cheque_Owner_Name { get; set; }
        public int Che_Cheque_Owner_Id_Fk { get; set; }
        public string Che_Cheque_No { get; set; }
        [DisplayFormat(DataFormatString = "{0:0}", ApplyFormatInEditMode = true)]
        public decimal Che_Cheque_Price { get; set; }
        public string Che_Desc { get; set; }
        public int Che_Request_Type { get; set; }
        public int Che_Status { get; set; }
        public string Che_Requester_FullName { get; set; }
        public string Che_Result_For_Request { get; set; }

        public int? Act_Status_His { get; set; }
        public string ActHis_Result { get; set; }
        public string Act_User_Worker_History_Full_Name { get; set; }
        public string ActHis_Worker_User_Id_Fk { get; set; }


        public int Che_Deleted { get; set; }
        public int? Che_Days_No_Actions { get; set; }
    }
    public class TM_Adver_Billboard_ViewModel
    {
        [Key]
        public int RT_Id { get; set; }
        public DateTime RT_Create_Date { get; set; }
        public string RT_Create_User_Id { get; set; }
        public string RT_Creator_User_FullName { get; set; }
        public string RT_Name { get; set; }
        public string RT_Number { get; set; }
        public string RT_Description { get; set; }
        public int RT_Status { get; set; }
        public int RT_Country_Id_Fk { get; set; }
        public string RT_Country_Name { get; set; }
        public int RT_State_Id_Fk { get; set; }
        public string RT_State_Name { get; set; }
        public int RT_City_Id_Fk { get; set; }
        public string RT_City_Name { get; set; }
        public int RT_Area_Id_Fk { get; set; }
        public string RT_Area_Name { get; set; }
        public string RT_Owner_Name { get; set; }
        public string RT_Owner_Tel { get; set; }
        public string RT_Owner_Mobile { get; set; }
        public bool RT_IsDeleted { get; set; }
    }
    public class TM_AllNews_ViewModel
    {
        [Key]
        public int News_Id { get; set; }
        public DateTime News_Create_Date { get; set; }
        public string News_Create_User_Id { get; set; }
        public string News_Creator_User_FullName { get; set; }
        public string News_Subject { get; set; }
        public string News_Body { get; set; }
        public string News_Body_HtmlText { get; set; }
        public bool News_Published_Status { get; set; }
        public string News_Image_Url { get; set; }
        public bool News_IsDeleted { get; set; }
        public string Part_Name { get; set; }
        public string News_Editor_ID { get; set; }
        public string News_Editor_Name { get; set; }
        public string News_Source { get; set; }
    }
    public class TM_Reminder_Setting_ViewModel
    {
        [Key]
        public int RemSet_Id { get; set; }
        public DateTime RemSet_Create_Date { get; set; }
        public string RemSet_Create_User_Id { get; set; }
        public string RemSet_Creator_User_FullName { get; set; }
        public bool RemSet_IsDeleted { get; set; }
        public string RemSet_Text { get; set; }
        public bool RemSet_Is_Periodic { get; set; }
        public int RemSet_Periodic_Interval { get; set; }
        public int RemSet_Periodic_number { get; set; }
        public DateTime RemSet_Date { get; set; }
        public string RemSet_Date_Text { get; set; }
        public string RemSet_Time { get; set; }
        public int RemSet_Afore_Number { get; set; }
        public int RemSet_Afore_Unit { get; set; }
        public string RemSet_Channels { get; set; }
        public int RemSet_Type { get; set; }
        public string RemSet_Opponent_Ids { get; set; }
        public string RemSet_Opponents { get; set; }
        public string RemSet_Dep_Ids { get; set; }
        public string RemSet_Deps { get; set; }
    }
    public class TM_Reminder_Detail_ViewModel
    {
        [Key]
        public int RemDet_Id { get; set; }
        public int RemDet_Master_Id { get; set; }
        public DateTime RemDet_Create_Date { get; set; }
        public string RemDet_Create_User_Id { get; set; }
        public string RemDet_Creator_User_FullName { get; set; }
        public bool RemDet_IsDeleted { get; set; }
        public string RemDet_Text { get; set; }
        public DateTime RemDet_Date { get; set; }
        public string RemDet_Date_Text { get; set; }
        public string RemDet_Time { get; set; }
        public string RemDet_Channel { get; set; }
        public string RemDet_Opponent { get; set; }
    }
    public class List_Car
    {
        [Key]
        public int Model_ID { get; set; }
        public string Model_Name { get; set; }
        public string Car_Plaque { get; set; }
        public string FullName { get; set; }
    }
    public class List_Car2
    {
        [Key]
        public int Model_ID { get; set; }
        public string Model_Name { get; set; }
        public string Car_Plaque { get; set; }
        public string FullName { get; set; }
        public string r2 { get; set; }
        public string r3 { get; set; }
        public string li { get; set; }
        public string l2 { get; set; }
    }
    public class List_Car3
    {
        [Key]
        public int Car_Id { get; set; }
        public string Car_Plaque { get; set; }
        public string FullName { get; set; }
    }
    public class List_Car6
    {
        [Key]
        public string Car_Plaque { get; set; }
    }
    public class List_Car4
    {
        [Key]
        public int Model_ID { get; set; }
        public string Model_Name { get; set; }
        public string Car_Plaque { get; set; }
        public string FullName { get; set; }
        public string Tra_National_Code { get; set; }
        public string Tra_Driver_Mobile { get; set; }
    }
    public class List_Car5
    {
        [Key]
        public int Model_ID { get; set; }
        public string Model_Name { get; set; }
        public string Car_Plaque { get; set; }
        public string FullName { get; set; }
        public string Tra_National_Code { get; set; }
        public string Tra_Driver_Mobile { get; set; }
        public string r2 { get; set; }
        public string r3 { get; set; }
        public string li { get; set; }
        public string l2 { get; set; }
    }
    public class Stock_Transportation_Items_ViewModel
    {
        [Key]
        public string Tra_Item_Item_Id { get; set; }
        public string Tra_Item_Item_Name { get; set; }
        public string Tra_Item_Item_Number { get; set; }
        public int Tra_Item_RowNumber { get; set; }
        public string Tra_Item_RefrenceType { get; set; }
        public string Tra_Item_RefrenceNumber { get; set; }
        public string Tra_Item_BrokerName { get; set; }
        public string Tra_Item_UnitName { get; set; }
        public string Tra_Item_PartName { get; set; }
        public decimal Tra_Item_Quantity { get; set; }
        public string Tra_Item_OrderStatus { get; set; }
        public string Tra_Item_ItemStatus { get; set; }
        public string Tra_Item_Description { get; set; }
        public decimal? Tra_Item_NetQuantity { get; set; }
        public string Tra_Item_Item_Date { get; set; }
        public string Tra_Item_Item_Address { get; set; }
        public int? Tra_Item_Item_Country_Id { get; set; }
        public string Tra_Item_Item_Country_Name { get; set; }
        public int? Tra_Item_Item_State_Id { get; set; }
        public string Tra_Item_Item_State_Name { get; set; }
        public int? Tra_Item_Item_City_Id { get; set; }
        public string Tra_Item_Item_City_Name { get; set; }
        public int? Tra_Item_Item_Area_Id { get; set; }
        public string Tra_Item_Item_Area_Name { get; set; }
        public string Tra_Item_Item_Description { get; set; }
    }
    public class Stock_Transportation_Items_ViewModel2
    {
        [Key]
        public int Tra_Item_Id { get; set; }
        public DateTime Tra_Item_Create_Date { get; set; }
        public string Tra_Item_Item_Id { get; set; }
        public string Tra_Item_Item_Name { get; set; }
        public string Tra_Item_Item_Number { get; set; }
        public int Tra_Item_RowNumber { get; set; }
        public string Tra_Item_RefrenceType { get; set; }
        public string Tra_Item_RefrenceNumber { get; set; }
        public string Tra_Item_BrokerName { get; set; }
        public string Tra_Item_UnitName { get; set; }
        public string Tra_Item_PartName { get; set; }
        public decimal Tra_Item_Quantity { get; set; }
        public string Tra_Item_OrderStatus { get; set; }
        public string Tra_Item_ItemStatus { get; set; }
        public string Tra_Item_Description { get; set; }
        public decimal? Tra_Item_NetQuantity { get; set; }
        public string Tra_Item_User_Id_Fk { get; set; }
        public string Tra_Item_User_FullName { get; set; }
        public string Tra_Item_Item_Date { get; set; }
        public string Tra_Item_Item_Address { get; set; }
        public bool Tra_Item_IsClearance { get; set; }
        public DateTime? Tra_Item_Clearance_Date { get; set; }
        public string Tra_Office_Expert_Name { get; set; }
        public string Tra_Clearance_Expert_Name { get; set; }
        public string Tra_Driver_Name { get; set; }
        public int? Tra_Item_Item_Country_Id { get; set; }
        public string Tra_Item_Item_Country_Name { get; set; }
        public int? Tra_Item_Item_State_Id { get; set; }
        public string Tra_Item_Item_State_Name { get; set; }
        public int? Tra_Item_Item_City_Id { get; set; }
        public string Tra_Item_Item_City_Name { get; set; }
        public int? Tra_Item_Item_Area_Id { get; set; }
        public string Tra_Item_Item_Area_Name { get; set; }
        public string Tra_Item_Item_Description { get; set; }
        public string Tra_Responsible_Clearance_Name { get; set; }
        public string Tra_Store_Name { get; set; }
        public string Tra_Freight_Name { get; set; }
        public decimal? Tra_Rent_Price { get; set; }
        public int Tra_Status { get; set; }
        public DateTime? Tra_Exit_From_Stock_Date { get; set; }
        public DateTime? Tra_PossibleEnter_To_Stock_Date { get; set; }
        public DateTime? Tra_Enter_To_Stock_Date { get; set; }
    }

    public class Stock_Transportation_Items_ViewModel3
    {
        [Key]
        public string Tra_Item_Item_Number { get; set; }
        public string Tra_Item_RefrenceNumber { get; set; }
        public string Tra_Item_PartName { get; set; }
        public string Tra_Item_Description { get; set; }
        public string Tra_Item_Item_Address { get; set; }
    }

    public class TM_Income_persons_visitors_ViewModel
    {
        [Key]
        public int IPV_Id { get; set; }
        public DateTime IPV_Create_Date { get; set; }
        public string IPV_User_Id_Fk { get; set; }
        public string IPV_User_Id_FullName { get; set; }
        public int IPV_Type { get; set; }
        public int IPV_Status { get; set; }
        public long? IPV_Customer_Id_Fk { get; set; }
        public string IPV_Name { get; set; }

        public string IPV_Mobile { get; set; }
        public string IPV_Company_name { get; set; }
        public string IPV_Target_User_Id_Fk { get; set; }
        public string IPV_Target_User_FullName { get; set; }
        public string IPV_Desc { get; set; }
        public string IPV_Check_Result { get; set; }
        public bool IPV_IsDeleted { get; set; }
        public DateTime? IPV_Enter_Date { get; set; }
        public string IPV_Enter_Date_Text { get; set; }
        public string IPV_Enter_Time { get; set; }
        public DateTime? IPV_Exit_Date { get; set; }
        public string IPV_Exit_Date_Text { get; set; }
        public string IPV_Exit_Time { get; set; }
        public string IPV_Wait_hour { get; set; }
    }
    public class Customer_Info

    {
        [Key]
        public long PartyID { get; set; }
        public string FullName { get; set; }
        public string Mobile { get; set; }
        public string CompanyName { get; set; }
    }


    public class TM_Strategy_Meetings_ViewModel

    {
        [Key]
        public int AMeet_Id { get; set; }
        public DateTime AMeet_Date { get; set; }
        public string AMeet_User_Id_Fk { get; set; }
        public string AMeet_Subject { get; set; }
        public int AMeet_Status { get; set; }
        public int AMeet_Type { get; set; }
        public DateTime? AMeet_Do_Date { get; set; }
        public string AMeet_Do_Date_Text { get; set; }
        public string AMeet_Duration { get; set; }
        public string AMeet_Persons_In_Meeting_Ids { get; set; }
        public string AMeet_Persons_In_Meeting_Names { get; set; }
        public string AMeet_Location { get; set; }
        public DateTime? AMeet_Reminder_Time { get; set; }
        public string AMeet_Reminder_Time_Text { get; set; }
        public string AMeet_Sms_Reminder { get; set; }
        public string AMeet_Desc { get; set; }
        public string AMeet_Related_Table_Name { get; set; }
        public int? AMeet_Realted_Id_Fk { get; set; }
        public int? AMeet_Form_Code { get; set; }

    }
    public class OrderList_Query
    {
        [Key]
        public long OrderID { get; set; }
        public string Number { get; set; }
        public DateTime Date { get; set; }
    }
    public class OrderList_ViewModel
    {
        [Key]
        public long OrderID { get; set; }
        public string Number { get; set; }
        public string Date { get; set; }
    }
    public class OrderItemList_ViewModel
    {
        [Key]
        public long OrderRef { get; set; }
        public int RowNumber { get; set; }
        public string RefrenceType { get; set; }
        public string RefrenceNumber { get; set; }
        public string BrokerName { get; set; }
        public string UnitName { get; set; }
        public string PartCode { get; set; }
        public string PartName { get; set; }
        public decimal Quantity { get; set; }
        public string OrderStatus { get; set; }
        public string ItemStatus { get; set; }
        public string Description { get; set; }
    }
    public class TM_Strategy_Meetings_Calendar_ViewModel

    {
        [Key]
        public int SMC_Id { get; set; }
        public DateTime SMC_Date { get; set; }
        public string SMC_User_Id_Fk { get; set; }
        public string SMC_Meeting_Name { get; set; }
        public string SMC_Secretary_Meeting_Name { get; set; }
        public string SMC_Meeting_Subject { get; set; }
        public string SMC_Chart_Node_Ids { get; set; }
        public int SMC_Meeting_Period_Type { get; set; }
        public string SMC_Desc { get; set; }
        public string SMC_Beneficiaries { get; set; }
    }

    public class TM_Management_Meetings_Calendar_ViewModel

    {
        [Key]
        public int SMC_Id { get; set; }
        public DateTime SMC_Date { get; set; }
        public string SMC_User_Id_Fk { get; set; }
        public string SMC_Meeting_Name { get; set; }
        public string SMC_Secretary_Meeting_Name { get; set; }
        public string SMC_Meeting_Subject { get; set; }
        public string SMC_Chart_Node_Ids { get; set; }
        public int SMC_Meeting_Period_Type { get; set; }
        public string SMC_Desc { get; set; }
        public string SMC_Beneficiaries { get; set; }
    }


    public class TM_Improgress_Projects_WebSite_ViewModel
    {
        [Key]
        public int Impp_Id { get; set; }
        public DateTime Impp_Create_Date { get; set; }
        public string Impp_Creator_User_Id_Fk { get; set; }
        public int Impp_Creator_Dep_Id_Fk { get; set; }
        public string Impp_Project_Subject { get; set; }
        public string Impp_Project_Descriptions { get; set; }
        public string Impp_Requester_User_Id_Fk { get; set; }
        public int Impp_Requester_Dep_Id_Fk { get; set; }
        public string Impp_Reason_Of_Project { get; set; }
        public DateTime? Impp_Project_Start_Date { get; set; }
        public string Impp_Project_Start_Date_Text { get; set; }
        public DateTime? Impp_Project_End_Date { get; set; }
        public string Impp_Project_End_Date_Text { get; set; }
        public int Impp_Project_Status { get; set; }
        public string Impp_Project_Actions { get; set; }
        public string Impp_Project_Creator_Full_Name { get; set; }
        public string Impp_Project_Requester_Full_Name { get; set; }
        public int Impp_Priority { get; set; }
        public int Impp_Score { get; set; }
        public int Impp_Number { get; set; }
        public string Impp_Problem { get; set; }
        public int? Impp_Type { get; set; }
        public string Impp_Last_Edit_User_Id_Fk { get; set; }
        public DateTime? Impp_Last_Edit_Date { get; set; }
        public bool Impp_Deleted { get; set; }
        public string Impp_LastEdit_User_FullName { get; set; }
        public string Impp_Worker_User_Id_Fk { get; set; }
        public string Impp_Editor_User_Id_Fk { get; set; }
        public DateTime? Impp_Needed_Do_Date { get; set; }
        public string Impp_Needed_Do_Date_Text { get; set; }
        public DateTime? Impp_Needed_Down_Date { get; set; }
        public string Impp_Needed_Down_Date_Text { get; set; }

        public string Impp_Worker_User_Id_Fk_Full_Name { get; set; }

        public string Impp_Editor_User_Id_Fk_Full_Name { get; set; }


    }
    public class TM_Improgress_Projects_WebSite_History_viewModel
    {
        [Key]
        public int ImppH_Id { get; set; }
        public int Impp_Id { get; set; }
        public string Impp_Project_Subject { get; set; }
        public string ImppH_Comment { get; set; }
    }

    public class TM_Improgress_Projects_Sales_ViewModel
    {
        [Key]
        public int Impp_Id { get; set; }
        public DateTime Impp_Create_Date { get; set; }
        public string Impp_Creator_User_Id_Fk { get; set; }
        public int Impp_Creator_Dep_Id_Fk { get; set; }
        public string Impp_Project_Subject { get; set; }
        public string Impp_Project_Descriptions { get; set; }
        public string Impp_Requester_User_Id_Fk { get; set; }
        public int Impp_Requester_Dep_Id_Fk { get; set; }
        public string Impp_Reason_Of_Project { get; set; }
        public DateTime? Impp_Project_Start_Date { get; set; }
        public string Impp_Project_Start_Date_Text { get; set; }
        public DateTime? Impp_Project_End_Date { get; set; }
        public string Impp_Project_End_Date_Text { get; set; }
        public int Impp_Project_Status { get; set; }
        public string Impp_Project_Actions { get; set; }
        public string Impp_Project_Creator_Full_Name { get; set; }
        public string Impp_Project_Requester_Full_Name { get; set; }
        public int Impp_Priority { get; set; }
        public int Impp_Score { get; set; }
        public int Impp_Number { get; set; }
        public string Impp_Problem { get; set; }
        public int? Impp_Type { get; set; }
        public string Impp_Last_Edit_User_Id_Fk { get; set; }
        public DateTime? Impp_Last_Edit_Date { get; set; }
        public bool Impp_Deleted { get; set; }
        public string Impp_LastEdit_User_FullName { get; set; }
        public string Impp_Worker_User_Id_Fk { get; set; }
        public string Impp_Editor_User_Id_Fk { get; set; }
        public DateTime? Impp_Needed_Do_Date { get; set; }
        public string Impp_Needed_Do_Date_Text { get; set; }
        public DateTime? Impp_Needed_Down_Date { get; set; }
        public string Impp_Needed_Down_Date_Text { get; set; }

        public string Impp_Worker_User_Id_Fk_Full_Name { get; set; }

        public string Impp_Editor_User_Id_Fk_Full_Name { get; set; }


    }
    public class TM_Improgress_Projects_Sales_History_viewModel
    {
        [Key]
        public int ImppH_Id { get; set; }
        public int Impp_Id { get; set; }
        public string Impp_Project_Subject { get; set; }
        public string ImppH_Comment { get; set; }
    }

    public class TM_Improgress_Projects_Accounting_ViewModel
    {
        [Key]
        public int Impp_Id { get; set; }
        public DateTime Impp_Create_Date { get; set; }
        public string Impp_Creator_User_Id_Fk { get; set; }
        public int Impp_Creator_Dep_Id_Fk { get; set; }
        public string Impp_Project_Subject { get; set; }
        public string Impp_Project_Descriptions { get; set; }
        public string Impp_Requester_User_Id_Fk { get; set; }
        public int Impp_Requester_Dep_Id_Fk { get; set; }
        public string Impp_Reason_Of_Project { get; set; }
        public DateTime? Impp_Project_Start_Date { get; set; }
        public string Impp_Project_Start_Date_Text { get; set; }
        public DateTime? Impp_Project_End_Date { get; set; }
        public string Impp_Project_End_Date_Text { get; set; }
        public int Impp_Project_Status { get; set; }
        public string Impp_Project_Actions { get; set; }
        public string Impp_Project_Creator_Full_Name { get; set; }
        public string Impp_Project_Requester_Full_Name { get; set; }
        public int Impp_Priority { get; set; }
        public int Impp_Score { get; set; }
        public int Impp_Number { get; set; }
        public string Impp_Problem { get; set; }
        public int? Impp_Type { get; set; }
        public string Impp_Last_Edit_User_Id_Fk { get; set; }
        public DateTime? Impp_Last_Edit_Date { get; set; }
        public bool Impp_Deleted { get; set; }
        public string Impp_LastEdit_User_FullName { get; set; }
        public string Impp_Worker_User_Id_Fk { get; set; }
        public string Impp_Editor_User_Id_Fk { get; set; }
        public DateTime? Impp_Needed_Do_Date { get; set; }
        public string Impp_Needed_Do_Date_Text { get; set; }
        public DateTime? Impp_Needed_Down_Date { get; set; }
        public string Impp_Needed_Down_Date_Text { get; set; }

        public string Impp_Worker_User_Id_Fk_Full_Name { get; set; }

        public string Impp_Editor_User_Id_Fk_Full_Name { get; set; }


    }
    public class TM_Improgress_Projects_Accounting_History_viewModel
    {
        [Key]
        public int ImppH_Id { get; set; }
        public int Impp_Id { get; set; }
        public string Impp_Project_Subject { get; set; }
        public string ImppH_Comment { get; set; }
    }

    public class TM_Improgress_Projects_HR_ViewModel
    {
        [Key]
        public int Impp_Id { get; set; }
        public DateTime Impp_Create_Date { get; set; }
        public string Impp_Creator_User_Id_Fk { get; set; }
        public int Impp_Creator_Dep_Id_Fk { get; set; }
        public string Impp_Project_Subject { get; set; }
        public string Impp_Project_Descriptions { get; set; }
        public string Impp_Requester_User_Id_Fk { get; set; }
        public int Impp_Requester_Dep_Id_Fk { get; set; }
        public string Impp_Reason_Of_Project { get; set; }
        public DateTime? Impp_Project_Start_Date { get; set; }
        public string Impp_Project_Start_Date_Text { get; set; }
        public DateTime? Impp_Project_End_Date { get; set; }
        public string Impp_Project_End_Date_Text { get; set; }
        public int Impp_Project_Status { get; set; }
        public string Impp_Project_Actions { get; set; }
        public string Impp_Project_Creator_Full_Name { get; set; }
        public string Impp_Project_Requester_Full_Name { get; set; }
        public int Impp_Priority { get; set; }
        public int Impp_Score { get; set; }
        public int Impp_Number { get; set; }
        public string Impp_Problem { get; set; }
        public int? Impp_Type { get; set; }
        public string Impp_Last_Edit_User_Id_Fk { get; set; }
        public DateTime? Impp_Last_Edit_Date { get; set; }
        public bool Impp_Deleted { get; set; }
        public string Impp_LastEdit_User_FullName { get; set; }
        public string Impp_Worker_User_Id_Fk { get; set; }
        public string Impp_Editor_User_Id_Fk { get; set; }
        public DateTime? Impp_Needed_Do_Date { get; set; }
        public string Impp_Needed_Do_Date_Text { get; set; }
        public DateTime? Impp_Needed_Down_Date { get; set; }
        public string Impp_Needed_Down_Date_Text { get; set; }

        public string Impp_Worker_User_Id_Fk_Full_Name { get; set; }

        public string Impp_Editor_User_Id_Fk_Full_Name { get; set; }


    }
    public class TM_Improgress_Projects_HR_History_viewModel
    {
        [Key]
        public int ImppH_Id { get; set; }
        public int Impp_Id { get; set; }
        public string Impp_Project_Subject { get; set; }
        public string ImppH_Comment { get; set; }
    }

    public class TM_AllBusiness_ViewModel
    {
        [Key]
        public int Bus_Id { get; set; }
        public string Bus_Name { get; set; }
        public int Bus_Country_Id_Fk { get; set; }
        public int Bus_State_Id_Fk { get; set; }
        public int Bus_City_Id_Fk { get; set; }
        public int Bus_Area_Id_Fk { get; set; }
        public string Bus_Country_Name { get; set; }
        public string Bus_State_Name { get; set; }
        public string Bus_City_Name { get; set; }
        public string Bus_Area_Name { get; set; }
        public string Bus_Address { get; set; }
        public string Bus_PostCode { get; set; }
        public string Bus_Description { get; set; }
        public string Bus_Creator_User_Id_Fk { get; set; }
        public DateTime Bus_Create_Date { get; set; }
        public bool Bus_IsDeleted { get; set; }
        public string Bus_User_FullName { get; set; }
        public string Bus_Responsible_Name { get; set; }
        public string Bus_Tel { get; set; }
        public string Bus_Mobile { get; set; }
    }
    public class TM_AllFreight_ViewModel
    {
        [Key]
        public int Fre_Id { get; set; }
        public string Fre_Name { get; set; }
        public int Fre_Country_Id_Fk { get; set; }
        public int Fre_State_Id_Fk { get; set; }
        public int Fre_City_Id_Fk { get; set; }
        public int Fre_Area_Id_Fk { get; set; }
        public string Fre_Country_Name { get; set; }
        public string Fre_State_Name { get; set; }
        public string Fre_City_Name { get; set; }
        public string Fre_Area_Name { get; set; }
        public string Fre_Address { get; set; }
        public string Fre_PostCode { get; set; }
        public string Fre_Description { get; set; }
        public string Fre_Creator_User_Id_Fk { get; set; }
        public DateTime Fre_Create_Date { get; set; }
        public bool Fre_IsDeleted { get; set; }
        public string Fre_Responsible_Name { get; set; }
        public string Fre_User_FullName { get; set; }
        public string Fre_Connector_Name { get; set; }
        public string Fre_Tel { get; set; }
        public string Fre_Mobile { get; set; }
        public string Fre_license_Number { get; set; }
        public int Fre_Status { get; set; }
    }
    public class TM_AllFreight_Driver_ViewModel
    {
        [Key]
        public int Fd_Id { get; set; }
        public string Fd_Name { get; set; }
        public string Fd_National_Code { get; set; }
        public int? Fd_CarModel { get; set; }
        public string Fd_CarModelName { get; set; }
        public string Fd_CarName { get; set; }
        public string Fd_CarPlaque { get; set; }
        public string Fd_Mobile { get; set; }
        public int Fd_Fre_Id_Fk { get; set; }
        public string Fd_Creator_User_Id_Fk { get; set; }
        public DateTime Fd_CreateDate { get; set; }
        public string Fd_User_FullName { get; set; }
        public string Fd_Freight_Name { get; set; }
        public bool Fd_IsDeleted { get; set; }
    }
    public class TM_Installing_BandSawMachine_Attachments_List_Query_ViewModel

    {
        public List<TM_Installing_BandSawMachine_Attachments_Query> TM_Installing_BandSawMachine_Attachments_List_Query_All { get; set; }

    }
    public class TM_Services_BandSawMachine_Attachments_List_Query_ViewModel

    {
        public List<TM_Services_BandSawMachine_Attachments_Query> TM_Services_BandSawMachine_Attachments_List_Query_All { get; set; }

    }

    public class TM_HR_Cultures_ViewModel

    {
        [Key]
        public int HR_Cultures_Id { get; set; }
        public DateTime HR_Cultures_Create_Date { get; set; }
        public string HR_Cultures_User_Id_Fk { get; set; }
        public string HR_Cultures_Name { get; set; }
        public string HR_Cultures_Goal { get; set; }
        public string HR_Cultures_Descriptions { get; set; }
        //public string Part_Name { get; set; }
        public string Create_User { get; set; }
        public bool HR_Cultures_IsDeleted { get; set; }
        public string HR_Cultures_Create_Date_Shamsi { get; set; }


    }
    public class TM_HR_Cultures_pagging
    {
        public List<TM_HR_Cultures_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Request_Graphics_Attachments_List_Query_ViewModel

    {
        public List<TM_Request_Graphics_Attachments_Query> TM_Request_Graphics_Attachments_List_Query_All { get; set; }

    }
    public class TM_Request_WebSite_Attachments_List_Query_ViewModel

    { 
        public List<TM_Request_WebSite_Attachments_Query> TM_Request_WebSite_Attachments_List_Query_All { get; set; }

    }
    public class TM_Request_Videos_Attachments_List_Query_ViewModel

    {
        public List<TM_Request_Videos_Attachments_Query> TM_Request_Videos_Attachments_List_Query_All { get; set; }

    }
    public class TM_All_Stakeholder_Type_ViewModel

    {
        [Key]
        public int Stkh_Id { get; set; }
        public DateTime Stkh_Create_Date { get; set; }
        public string Stkh_User_Id_Fk { get; set; }
        public int Stkh_Code { get; set; }
        public int Stkh_Type { get; set; }
        public string Stkh_Title { get; set; }
        public string Stkh_Desc { get; set; }
        public string Stkh_FullName { get; set; }
    }

    public class TM_All_Accident_Type_ViewModel

    {
        [Key]
        public int Aacc_Id { get; set; }
        public DateTime Aacc_Create_Date { get; set; }
        public string Aacc_User_Id_Fk { get; set; }
        public int? Aacc_Code { get; set; }
        public int Aacc_Type { get; set; }
        public string Aacc_Title { get; set; }
        public string Aacc_Desc { get; set; }
        public string Aacc_FullName { get; set; }
    }

    //لیست حوادث ثبت شده

    public class TM_HR_Accident_Events_ViewModel
    {
        [Key]
        public int Merit_Id { get; set; }
        public DateTime Merit_Create_Date { get; set; }
        public string Merit_User_Id_Fk { get; set; }
        public string UserName { get; set; }
        //public string Merit_From_User_Id_Fk { get; set; }
        public long? Merit_From_User_Id_Fk { get; set; }
        public string FromUserName { get; set; }
        public string Merit_User_Post { get; set; }
        public int Merit_Reason { get; set; }
        public string Merit_Body { get; set; }
        public string Merit_Desc { get; set; }
        public int Merit_Status { get; set; }
        public string Merit_Result { get; set; }
        public string Aacc_Accident_Name { get; set; }
        public string Merit_Accident_Place { get; set; }
        public string Merit_Corrective_Measures { get; set; }
        public DateTime? Merit_Event_Date { get; set; }
        public string Merit_Event_Date_Text { get; set; }
        public bool Merit_Deleted { get; set; }

    }

    public class TM_HR_Accident_Events_ViewModel_pagging
    {
        public List<TM_HR_Accident_Events_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    public class TM_Improgress_Projects_Systems_Methods_ViewModel
    {
        [Key]
        public int Impp_Id { get; set; }
        public DateTime Impp_Create_Date { get; set; }
        public string Impp_Creator_User_Id_Fk { get; set; }
        public int Impp_Creator_Dep_Id_Fk { get; set; }
        public string Impp_Project_Subject { get; set; }
        public string Impp_Project_Descriptions { get; set; }
        public string Impp_Requester_User_Id_Fk { get; set; }
        public int Impp_Requester_Dep_Id_Fk { get; set; }
        public string Impp_Reason_Of_Project { get; set; }
        public DateTime? Impp_Project_Start_Date { get; set; }
        public string Impp_Project_Start_Date_Text { get; set; }
        public DateTime? Impp_Project_End_Date { get; set; }
        public string Impp_Project_End_Date_Text { get; set; }
        public int Impp_Project_Status { get; set; }
        public string Impp_Project_Actions { get; set; }
        public string Impp_Project_Creator_Full_Name { get; set; }
        public string Impp_Project_Requester_Full_Name { get; set; }
        public int Impp_Priority { get; set; }
        public int Impp_Score { get; set; }
        public int Impp_Number { get; set; }
        public string Impp_Problem { get; set; }
        public int? Impp_Type { get; set; }
        public string Impp_Last_Edit_User_Id_Fk { get; set; }
        public DateTime? Impp_Last_Edit_Date { get; set; }
        public bool Impp_Deleted { get; set; }
        public string Impp_LastEdit_User_FullName { get; set; }
        public string Impp_Worker_User_Id_Fk { get; set; }
        public string Impp_Editor_User_Id_Fk { get; set; }
        public DateTime? Impp_Needed_Do_Date { get; set; }
        public string Impp_Needed_Do_Date_Text { get; set; }
        public DateTime? Impp_Needed_Down_Date { get; set; }
        public string Impp_Needed_Down_Date_Text { get; set; }
        public int Impp_Task_Number { get; set; }
        public string Impp_Worker_User_Id_Fk_Full_Name { get; set; }

        public string Impp_Editor_User_Id_Fk_Full_Name { get; set; }


    }
    public class TM_Improgress_Projects_Systems_Methods_History_viewModel
    {
        [Key]
        public int ImppH_Id { get; set; }
        public int Impp_Id { get; set; }
        public string Impp_Project_Subject { get; set; }
        public string ImppH_Comment { get; set; }
    }

    public class TM_All_Management_Warnings_ViewModel

    {
        [Key]
        public int Stkh_Id { get; set; }
        public DateTime Stkh_Create_Date { get; set; }
        public string Stkh_User_Id_Fk { get; set; }
        public int Stkh_Code { get; set; }
        public int Stkh_Type { get; set; }
        public string Stkh_Title { get; set; }
        public string Stkh_Desc { get; set; }
        public string Stkh_FullName { get; set; }
    }

    public class TM_Improgress_Projects_Systems_Methods_Products_ViewModel
    {
        [Key]
        public int Impp_Id { get; set; }
        public DateTime Impp_Create_Date { get; set; }
        public string Impp_Creator_User_Id_Fk { get; set; }
        public int Impp_Creator_Dep_Id_Fk { get; set; }
        public string Impp_Project_Subject { get; set; }
        public string Impp_Project_Descriptions { get; set; }
        public string Impp_Requester_User_Id_Fk { get; set; }
        public int Impp_Requester_Dep_Id_Fk { get; set; }
        public string Impp_Reason_Of_Project { get; set; }
        public DateTime? Impp_Project_Start_Date { get; set; }
        public string Impp_Project_Start_Date_Text { get; set; }
        public DateTime? Impp_Project_End_Date { get; set; }
        public string Impp_Project_End_Date_Text { get; set; }
        public int Impp_Project_Status { get; set; }
        public string Impp_Project_Actions { get; set; }
        public string Impp_Project_Creator_Full_Name { get; set; }
        public string Impp_Project_Requester_Full_Name { get; set; }
        public int Impp_Priority { get; set; }
        public int Impp_Score { get; set; }
        public int Impp_Number { get; set; }
        public string Impp_Problem { get; set; }
        public int? Impp_Type { get; set; }
        public string Impp_Last_Edit_User_Id_Fk { get; set; }
        public DateTime? Impp_Last_Edit_Date { get; set; }
        public bool Impp_Deleted { get; set; }
        public string Impp_LastEdit_User_FullName { get; set; }
        public string Impp_Worker_User_Id_Fk { get; set; }
        public string Impp_Editor_User_Id_Fk { get; set; }
        public DateTime? Impp_Needed_Do_Date { get; set; }
        public string Impp_Needed_Do_Date_Text { get; set; }
        public DateTime? Impp_Needed_Down_Date { get; set; }
        public string Impp_Needed_Down_Date_Text { get; set; }

        public string Impp_Worker_User_Id_Fk_Full_Name { get; set; }

        public string Impp_Editor_User_Id_Fk_Full_Name { get; set; }


    }
    public class TM_Improgress_Projects_Systems_Methods_Products_History_viewModel
    {
        [Key]
        public int ImppH_Id { get; set; }
        public int Impp_Id { get; set; }
        public string Impp_Project_Subject { get; set; }
        public string ImppH_Comment { get; set; }
    }
    public class TM_Stock_Emplooye_ViewModel
    {
        [Key]
        public int SE_Id { get; set; }
        public DateTime SE_CreateDate { get; set; }
        public string SE_User_Id_Fk { get; set; }
        public string SE_User_FullName { get; set; }
        public int SE_Stock_Id_FK { get; set; }
        public string SE_Stock_Name { get; set; }
        public string SE_Stock_User_Id { get; set; }
        public string SE_Stock_User_FullName { get; set; }
        public int SE_PlaceType { get; set; }
    }

    public class TM_Question_Answer_Group_ViewModel

    {
        [Key]
        public int QAG_Id { get; set; }
        public DateTime QAG_Create_Date { get; set; }
        public string QAG_User_Id_Fk { get; set; }
        public string QAG_Title { get; set; }
        public string QAG_Desc { get; set; }
        public string QAG_FullName { get; set; }
    }

    public class TM_Question_Answer_ViewModel
    {
        [Key]
        public int QA_Id { get; set; }
        public DateTime QA_Create_Date { get; set; }
        public string QA_User_Id_Fk { get; set; }
        public string QA_Subject { get; set; }
        public int QA_Type_A_Q { get; set; }
        public int QA_Id_Fk { get; set; }
        public int QA_Question_Score { get; set; }
        public int QA_Answer_Score { get; set; }
        public int QA_Published { get; set; }
        public string QA_Published_User_Id_Fk { get; set; }
        public int QA_Group_Id_Fk { get; set; }
        public string QA_User_Full_Name_Qu { get; set; }
        public string QA_Group_Name { get; set; }
        public int QA_Deleted { get; set; }
        public string QA_User_FullName { get; set; }
        public int QA_Answer_Count { get; set; }


    }

    public class QA_List_Answer_Query_ViewModel

    {
        public List<TM_Question_Answer_Query> TM_Question_Answer_Query_Query_All { get; set; }

    }

    public class TM_All_Accident_Type2_ViewModel

    {
        [Key]
        public int Aacc_Id { get; set; }
        public DateTime Aacc_Create_Date { get; set; }
        public string Aacc_User_Id_Fk { get; set; }
        public int? Aacc_Code { get; set; }
        public int Aacc_Type { get; set; }
        public string Aacc_Title { get; set; }
        public string Aacc_Desc { get; set; }
        public string Aacc_FullName { get; set; }
    }
 
    public class TM_Introduction_Force_ViewModel
    {
        [Key]
        public int IF_Id { get; set; }
        public DateTime IF_CreateDate { get; set; }
        public string IF_User_Id_Fk { get; set; }
        public string IF_User_FullName { get; set; }
        public string IF_User_Post { get; set; }
        public string IF_Force_FullName { get; set; }
        public int IF_Force_Post_Id { get; set; }
        public string IF_Force_Post_Title { get; set; }
        public string IF_Description { get; set; }
        public int IF_Status { get; set; }
        public bool IF_IsDeleted { get; set; }
    }
    public class TM_AllJobs_ViewModel2
    {
        [Key]
        public string Job_Full_Name { get; set; }

    }

    public class TM_Systemization_AINeeds_ViewModel
    {
        [Key]
        public int RT_Id { get; set; }
        public DateTime RT_Create_Date { get; set; }
        public string RT_Create_User_Id { get; set; }
        public string RT_Name { get; set; }
        public string RT_Subject { get; set; }
        public string RT_Body { get; set; }
        public string RT_Description { get; set; }
        public int RT_Status { get; set; }
        public int RT_Type { get; set; }
        public DateTime? RT_Date1 { get; set; }
        public string RT_Date1_Text { get; set; }
        public DateTime? RT_Date2 { get; set; }
        public string RT_Date2_Text { get; set; }
        public string RT_Text1 { get; set; }
        public string RT_Text2 { get; set; }
        public int RT_Select1 { get; set; }
        public int RT_Select2 { get; set; }
        public string RT_Saver_FullName { get; set; }

    }
    public class TM_Mobile_Employee_ViewModel
    {
        [Key]
        public int ME_Id { get; set; }
        public string ME_Number { get; set; }
        public string ME_Operator { get; set; }
        public string ME_Owner { get; set; }
        public string ME_Transferee_Id_Fk { get; set; }
        public string ME_Transferee_FullName { get; set; }
        public string ME_Transferee_Post { get; set; }
        public DateTime? ME_Transferee_Cart_Date { get; set; }
        public string ME_Transferee_Cart_Date_Text { get; set; }
        public string ME_Mobile_Model { get; set; }
        public DateTime? ME_Transferee_Mobile_Date { get; set; }
        public string ME_Transferee_Mobile_Date_Text { get; set; }
        public string ME_User_Id_Fk { get; set; }
        public string ME_User_FullName { get; set; }
        public DateTime ME_CreateDate { get; set; }
        public bool ME_IsDeleted { get; set; }
        public int ME_Status { get; set; }
    }

    public class TM_HR_Safty_ViewModel
    {
        [Key]
        public int RT_Id { get; set; }
        public DateTime RT_Create_Date { get; set; }
        public string RT_Create_User_Id { get; set; }
        public string RT_Name { get; set; }
        public string RT_Subject { get; set; }
        public string RT_Body { get; set; }
        public string RT_Description { get; set; }
        public int RT_Status { get; set; }
        public int RT_Type { get; set; }
        public DateTime? RT_Date1 { get; set; }
        public string RT_Date1_Text { get; set; }
        public DateTime? RT_Date2 { get; set; }
        public string RT_Date2_Text { get; set; }
        public string RT_Text1 { get; set; }
        public string RT_Text2 { get; set; }
        public int RT_Select1 { get; set; }
        public int RT_Select2 { get; set; }
        public string RT_Saver_FullName { get; set; }
        public bool RT_IsDeleted { get; set; }
        public string RT_Disease_control_solution { get; set; }

    }

    //علاقه شخصی
    public class TM_HR_Faverite_ViewModel
    {
        [Key]
        public int RT_Id { get; set; }
        public DateTime RT_Create_Date { get; set; }
        public string RT_Create_User_Id { get; set; }
        public string RT_Name { get; set; }
        public string RT_Subject { get; set; }
        public string RT_Body { get; set; }
        public string RT_Description { get; set; }
        public int RT_Status { get; set; }
        public int RT_Type { get; set; }
        public DateTime? RT_Date1 { get; set; }
        public string RT_Date1_Text { get; set; }
        public DateTime? RT_Date2 { get; set; }
        public string RT_Date2_Text { get; set; }
        public string RT_Text1 { get; set; }
        public string RT_Text2 { get; set; }
        public int RT_Select1 { get; set; }
        public int RT_Select2 { get; set; }
        public bool RT_IsDeleted { get; set; }
        public string RT_Saver_FullName { get; set; }
    }

    public class TM_HR_Faverite_ViewModel_pagging
    {
        public List<TM_HR_Faverite_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_HR_Educations_ViewModel
    {
        [Key]
        public int RT_Id { get; set; }
        public DateTime RT_Create_Date { get; set; }
        public string RT_Create_User_Id { get; set; }
        public string RT_Name { get; set; }
        public string RT_Subject { get; set; }
        public string RT_Body { get; set; }
        public string RT_Description { get; set; }
        public int RT_Status { get; set; }
        public int RT_Type { get; set; }
        public DateTime? RT_Date1 { get; set; }
        public string RT_Date1_Text { get; set; }
        public DateTime? RT_Date2 { get; set; }
        public string RT_Date2_Text { get; set; }
        public string RT_Text1 { get; set; }
        public string RT_Text2 { get; set; }
        public int RT_Select1 { get; set; }
        public int RT_Select2 { get; set; }
        public string RT_Saver_FullName { get; set; }

    }
    public class TM_Psychology_File_ViewModel
    {
        [Key]
        public int PF_Id { get; set; }
        public long PF_Employee_Id_Fk { get; set; }
        public string PF_Employee_FullName { get; set; }
        public DateTime? PF_Needed_Date { get; set; }
        public string PF_Needed_Date_Text { get; set; }
        public string PF_Needed_Time { get; set; }
        public string PF_Subject_Title { get; set; }
        public string PF_Description_Consultation { get; set; }
        public string PF_Description_Solution { get; set; }
        public int PF_Status { get; set; }
        public DateTime? PF_Meeting_Date { get; set; }
        public string PF_Meeting_Date_Text { get; set; }
        public string PF_Meeting_Time { get; set; }
        public string PF_User_Id_Fk { get; set; }
        public string PF_User_FullName { get; set; }
        public DateTime PF_Create_Date { get; set; }
        public bool PF_IsDeleted { get; set; }
    }
    public class TM_Party_Supplier_ViewModel
    {
        [Key]
        public int PS_ID { get; set; }
        public long PS_PartyID { get; set; }
        public string PS_Code { get; set; }
        public int PS_Status { get; set; }
        public string PS_User_ID_Fk { get; set; }
        public DateTime PS_CreateDate { get; set; }
        public int PS_SamanehType { get; set; }
        public string PS_Discription { get; set; }
        public int PS_LastRecord { get; set; }
        public string User_FullName { get; set; }
    }
    public class TM_Social_Responsibility_Needy_Party_ViewModel
    {
        [Key]
        public int Prt_Id { get; set; }
        public int Prt_P_C { get; set; }
        public int Prt_Type { get; set; }
        public int Prt_Gender { get; set; }
        public string Prt_First_Name { get; set; }
        public string Prt_Last_Name { get; set; }
        public string Prt_Company_Name { get; set; }
        public string Prt_Show_Name { get; set; }
        public string Prt_Person_NationalID { get; set; }
        public string Prt_Company_NationalID { get; set; }
        public string Prt_Show_NationalID { get; set; }
        public string Prt_Main_Tel { get; set; }
        public string Prt_Mobile_Tel { get; set; }
        public int Prt_Country_Id_Fk { get; set; }
        public string Prt_Country_Name { get; set; }
        public int Prt_State_Id_Fk { get; set; }
        public string Prt_State_Name { get; set; }
        public int Prt_City_Id_Fk { get; set; }
        public string Prt_City_Name { get; set; }
        public int Prt_Area_Id_Fk { get; set; }
        public string Prt_Area_Name { get; set; }
        public string Prt_Address { get; set; }
        public string Prt_PostCode { get; set; }
        public string Prt_Description { get; set; }
        public int Prt_Last_Status { get; set; }
        public string Prt_Creator_User_Id_Fk { get; set; }
        public string Prt_User_FullName { get; set; }
        public DateTime Prt_Create_Date { get; set; }
        public int? Prt_SubType { get; set; }
        public string SubType { get; set; }
    }
    public class TM_Social_Responsibility_Needy_ViewModel
    {
        [Key]
        public int SRN_Id { get; set; }
        public int Prt_Id { get; set; }
        public int Prt_Gender { get; set; }
        public string Prt_Show_Name { get; set; }
        public string Prt_Show_NationalID { get; set; }
        public string Prt_Main_Tel { get; set; }
        public string Prt_Mobile_Tel { get; set; }
        public string Prt_Country_Name { get; set; }
        public string Prt_State_Name { get; set; }
        public string Prt_City_Name { get; set; }
        public string Prt_Area_Name { get; set; }
        public string Prt_Address { get; set; }
        public string Prt_PostCode { get; set; }
        public string Prt_Description { get; set; }
        public int Prt_Last_Status { get; set; }
        public DateTime Prt_Create_Date { get; set; }
        public DateTime SRN_CreateDate { get; set; }
        public DateTime? SRN_LastNeedDate { get; set; }
        public string SRN_LastNeedDate_Text { get; set; }
        public int SRN_NeedType { get; set; }
        public string SRN_Description { get; set; }
        public decimal? SRN_NeedPrice { get; set; }
        public int SRN_PaymentCount { get; set; }
        public string SRN_User_Id_Fk { get; set; }
        public string User_FullName { get; set; }
        public bool SRN_IsDeleted { get; set; }
    }
    public class TM_Needy_List
    {
        [Key]
        public int Prt_Id { get; set; }
        public string Prt_Show_Name { get; set; }
    }


    public class TM_HR_Merit_Page_All_ViewModel
    {
        [Key]
        public int RT_Id { get; set; }
        public DateTime RT_Create_Date { get; set; }
        public string RT_Create_User_Id { get; set; }
        public string RT_Name { get; set; }
        public string RT_Subject { get; set; }
        public string RT_Body { get; set; }
        public string RT_Description { get; set; }
        public int RT_Status { get; set; }
        public int RT_Type { get; set; }
        public DateTime? RT_Date1 { get; set; }
        public string RT_Date1_Text { get; set; }
        public DateTime? RT_Date2 { get; set; }
        public string RT_Date2_Text { get; set; }
        public string RT_Text1 { get; set; }
        public string RT_Text2 { get; set; }
        public int RT_Select1 { get; set; }
        public int RT_Select2 { get; set; }
        public string RT_Saver_FullName { get; set; }
        public string RT_Definition { get; set; }
        public string RT_Instance { get; set; }
        public bool RT_IsDeleted { get; set; }


    }
    public class TM_HR_Merit_Page_All_ViewModel_pagging
    {
        public List<TM_HR_Merit_Page_All_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_PR_Magazine_All_ViewModel
    {
        [Key]
        public int RT_Id { get; set; }
        public DateTime RT_Create_Date { get; set; }
        public string RT_Create_User_Id { get; set; }
        public string RT_Name { get; set; }
        public string RT_Subject { get; set; }
        public string RT_Body { get; set; }
        public string RT_Description { get; set; }
        public int RT_Status { get; set; }
        public int RT_Type { get; set; }
        public DateTime? RT_Date1 { get; set; }
        public string RT_Date1_Text { get; set; }
        public DateTime? RT_Date2 { get; set; }
        public string RT_Date2_Text { get; set; }
        public string RT_Text1 { get; set; }
        public string RT_Text2 { get; set; }
        public int RT_Select1 { get; set; }
        public int RT_Select2 { get; set; }
        public string RT_Saver_FullName { get; set; }

    }

    public class TM_PR_Occasion_ViewModel
    {
        [Key]
        public int RT_Id { get; set; }
        public DateTime RT_Create_Date { get; set; }
        public string RT_Create_User_Id { get; set; }
        public string RT_Name { get; set; }
        public string RT_Subject { get; set; }
        public string RT_Body { get; set; }
        public string RT_Description { get; set; }
        public int RT_Status { get; set; }
        public int RT_Type { get; set; }
        public DateTime? RT_Date1 { get; set; }
        public string RT_Date1_Text { get; set; }
        public DateTime? RT_Date2 { get; set; }
        public string RT_Date2_Text { get; set; }
        public string RT_Text1 { get; set; }
        public string RT_Text2 { get; set; }
        public int RT_Select1 { get; set; }
        public int RT_Select2 { get; set; }
        public string RT_Saver_FullName { get; set; }
        public bool RT_IsDeleted { get; set; }

    }
    public class TM_PR_Occasion_ViewModel_pagging
    {
        public List<TM_PR_Occasion_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }



    public class TM_Education_Article_ViewModel
    {
        [Key]
        public int RT_Id { get; set; }
        public DateTime RT_Create_Date { get; set; }
        public string RT_Create_User_Id { get; set; }
        public string RT_Name { get; set; }
        public string RT_Subject { get; set; }
        public string RT_Body { get; set; }
        public string RT_Description { get; set; }
        public int RT_Status { get; set; }
        public int RT_Type { get; set; }
        public DateTime? RT_Date1 { get; set; }
        public string RT_Date1_Text { get; set; }
        public DateTime? RT_Date2 { get; set; }
        public string RT_Date2_Text { get; set; }
        public string RT_Text1 { get; set; }
        public string RT_Text2 { get; set; }
        public int RT_Select1 { get; set; }
        public int RT_Select2 { get; set; }
        public string RT_Saver_FullName { get; set; }

    }
    public class TM_Performance_Appraisal_Officials_ViewModel
    {
        [Key]
        public int PAO_Id { get; set; }
        public long PAO_Evaluator_Id { get; set; }
        public string PAO_Evaluator_FullName { get; set; }
        public string PAO_Parts_Id { get; set; }
        public string PAO_Parts_Name { get; set; }
        public DateTime PAO_Create_Date { get; set; }
        public string PAO_User_Id_Fk { get; set; }
        public string PAO_User_FullName { get; set; }
        public bool PAO_IsDeleted { get; set; }
    }
    public class TM_Key_Indicators_ViewModel
    {
        [Key]
        public int KI_Id { get; set; }
        public string KI_IndicatorName { get; set; }
        public int KI_Part_Id { get; set; }
        public string KI_Part_Name { get; set; }
        public string KI_Description { get; set; }
        public DateTime KI_Create_Date { get; set; }
        public string KI_User_Id_Fk { get; set; }
        public string KI_User_FullName { get; set; }
        public bool KI_IsDeleted { get; set; }
    }

    public class TM_Request_For_Resignatin_ViewModel
    {
        [Key]
        public int RT_Id { get; set; }
        public DateTime RT_Create_Date { get; set; }
        public string RT_Create_User_Id { get; set; }
        public string RT_Name { get; set; }
        public string RT_Subject { get; set; }
        public string RT_Body { get; set; }
        public string RT_Description { get; set; }
        public int RT_Status { get; set; }
        public int RT_Type { get; set; }
        public DateTime? RT_Date1 { get; set; }
        public string RT_Date1_Text { get; set; }
        public DateTime? RT_Date2 { get; set; }
        public string RT_Date2_Text { get; set; }
        public string RT_Text1 { get; set; }
        public string RT_Text2 { get; set; }
        public int RT_Select1 { get; set; }
        public int RT_Select2 { get; set; }
        public string RT_Saver_FullName { get; set; }
        public bool RT_IsDeleted { get; set; }

    }

    public class TM_Request_For_Clothes_ViewModel
    {
        [Key]
        public int RT_Id { get; set; }
        public DateTime RT_Create_Date { get; set; }
        public string RT_Create_User_Id { get; set; }
        public string RT_Name { get; set; }
        public string RT_Subject { get; set; }
        public string RT_Body { get; set; }
        public string RT_Description { get; set; }
        public int RT_Status { get; set; }
        public int RT_Type { get; set; }
        public DateTime? RT_Date1 { get; set; }
        public string RT_Date1_Text { get; set; }
        public DateTime? RT_Date2 { get; set; }
        public string RT_Date2_Text { get; set; }
        public string RT_Text1 { get; set; }
        public string RT_Text2 { get; set; }
        public int RT_Select1 { get; set; }
        public int RT_Select2 { get; set; }
        public string RT_Saver_FullName { get; set; }
        public bool RT_IsDeleted { get; set; }
    }

    public class TM_Request_For_Clothes_pagging
    {
        public List<TM_Request_For_Clothes_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Job_Advertisement_ViewModel
    {
        [Key]
        public int JA_Id { get; set; }
        public string JA_AdvertisementName { get; set; }
        public int JA_Part_Id { get; set; }
        public string JA_Part_Name { get; set; }
        public string JA_Description { get; set; }
        public DateTime JA_Create_Date { get; set; }
        public string JA_User_Id_Fk { get; set; }
        public string JA_User_FullName { get; set; }
        public bool JA_IsDeleted { get; set; }
        public int JA_Status { get; set; }
    }
    public class TM_Job_Advertisement_SourcesPublication_ViewModel
    {
        [Key]
        public int JASP_Id { get; set; }
        public string JASP_SiteName { get; set; }
        public string JASP_SiteAddress { get; set; }
        public string JASP_Description { get; set; }
        public DateTime JASP_Create_Date { get; set; }
        public string JASP_User_Id_Fk { get; set; }
        public string JASP_User_FullName { get; set; }
        public bool JASP_IsDeleted { get; set; }
    }
    public class TM_Protest_ViewModelDashboard
    {
        [Key]
        public int Pro_ID { get; set; }
        public string Pro_Tracking_Number { get; set; }
        public string Pro_Customer_FullName { get; set; }
        public string Pro_Body { get; set; }
        public string ResponsibleFullName { get; set; }
        public DateTime Pro_Create_Date { get; set; }
        public string Pro_Status { get; set; }
        public string Pro_Connector_FullName { get; set; }
        public string Pro_Customer_Mobile { get; set; }
        public string UserFullName { get; set; }
    }

    public class TM_Request_For_LC_Warranty_ViewModel

    {
        [Key]
        public int RLCC_Id { get; set; }
        public DateTime RLCC_Create_Date { get; set; }
        public string RLCC_User_Id_Fk { get; set; }
        public string RLCC_First_Name { get; set; }
        public string RLCC_Last_Name { get; set; }
        public string RLCC_Company_name { get; set; }
        [DisplayFormat(DataFormatString = "{0:0}", ApplyFormatInEditMode = true)]
        public Decimal RLCC_Price { get; set; }
        public string RLCC_Qutation_No { get; set; }
        public int RLCC_Qutation_Id_Fk { get; set; }
        public int RLCC_Status { get; set; }
        public string RLCC_Desc { get; set; }
        public string RLCC_Requester_FullName { get; set; }
        public string RLCC_Check_Result { get; set; }
        public int RLCC_Type { get; set; }
        public DateTime? RLCC_Due_Date { get; set; }
        public DateTime? RLCC_Deposit_Date { get; set; }
        public string RLCC_Due_Date_Text { get; set; }
        public string RLCC_Deposit_Date_Text { get; set; }
        public string RLCC_Openig_Bank { get; set; }
        public string RLCC_Employing_Bank { get; set; }
    }

    public class TM_Request_For_LC_Cheque_ViewModel

    {
        [Key]
        public int RLCC_Id { get; set; }
        public DateTime RLCC_Create_Date { get; set; }
        public string RLCC_User_Id_Fk { get; set; }
        public string RLCC_First_Name { get; set; }
        public string RLCC_Last_Name { get; set; }
        public string RLCC_Company_name { get; set; }
        [DisplayFormat(DataFormatString = "{0:0}", ApplyFormatInEditMode = true)]
        public Decimal RLCC_Price { get; set; }
        public string RLCC_Qutation_No { get; set; }
        public int RLCC_Qutation_Id_Fk { get; set; }
        public int RLCC_Status { get; set; }
        public string RLCC_Desc { get; set; }
        public string RLCC_Requester_FullName { get; set; }
        public string RLCC_Check_Result { get; set; }
        public int RLCC_Type { get; set; }
        public DateTime? RLCC_Due_Date { get; set; }
        public DateTime? RLCC_Deposit_Date { get; set; }
        public string RLCC_Due_Date_Text { get; set; }
        public string RLCC_Deposit_Date_Text { get; set; }
        public string RLCC_Openig_Bank { get; set; }
        public string RLCC_Employing_Bank { get; set; }
    }

    public class TM_Tel_QC_ViewModel
    {
        [Key]
        public int RT_Id { get; set; }
        public DateTime RT_Create_Date { get; set; }
        public string RT_Create_User_Id { get; set; }
        public string RT_Name { get; set; }
        public string RT_Subject { get; set; }
        public string RT_Body { get; set; }
        public string RT_Description { get; set; }
        public int RT_Status { get; set; }
        public int RT_Type { get; set; }
        public DateTime? RT_Date1 { get; set; }
        public string RT_Date1_Text { get; set; }
        public DateTime? RT_Date2 { get; set; }
        public string RT_Date2_Text { get; set; }
        public string RT_Text1 { get; set; }
        public string RT_Text2 { get; set; }
        public string RT_Text3 { get; set; }
        public string RT_Text4 { get; set; }
        public int? RT_Select1 { get; set; }
        public int? RT_Select2 { get; set; }
        public string RT_Saver_FullName { get; set; }
        public string RT_Saver_FullName2 { get; set; }
        public string RT_Saver_FullName3 { get; set; }
        public Decimal? RT_Price { get; set; }
        public string RT_Reason_Q { get; set; }
        public string RT_Reason_Q2 { get; set; }
        public bool RT_IsDeleted { get; set; }
        public int? RT_Part_Id_Fk { get; set; }
        public string RT_Part_Name { get; set; }
        public int? RT_Company_Id_Fk { get; set; }
    }
    public class TM_Educations_License_ViewModel

    {
        [Key]
        public int Edu_License_Id { get; set; }
        public string Edu_Name { get; set; }
        public DateTime? Edu_Create_Date { get; set; }
        public string Edu_User_Id_Fk { get; set; }
        public bool Edu_IsDeleted { get; set; }
        public string Edu_User_FirstName { get; set; }
        public string Edu_User_LastName { get; set; }

    }
    public class TM_Edications_School_ViewModel
    {
        [Key]
        public int Prt_Id { get; set; }
        public string Prt_Company_Name { get; set; }
        public string Prt_Main_Tel { get; set; }
        public string Prt_Address { get; set; }
        //public string ES_License_Id { get; set; }
        //public string ES_License_Name { get; set; }
        //public string ES_Course_Id { get; set; }
        //public string ES_Course_Name { get; set; }
        public DateTime Prt_Create_Date { get; set; }
        public string Prt_Creator_User_Id_Fk { get; set; }
        public string Prt_User_FullName { get; set; }
        public int Prt_Country_Id_Fk { get; set; }
        public int Prt_State_Id_Fk { get; set; }
        public int Prt_City_Id_Fk { get; set; }
        public int Prt_Area_Id_Fk { get; set; }
        public string Prt_Country_Name { get; set; }
        public string Prt_State_Name { get; set; }
        public string Prt_City_Name { get; set; }
        public string Prt_Area_Name { get; set; }
        public string Courses { get; set; }
        public string Licenses { get; set; }
        public string Prt_Internal_Tel { get; set; }
        public string Prt_WebSite { get; set; }
        public string Prt_Last_Name { get; set; }
        public string Prt_Company_Owner { get; set; }
    }
    public class TM_Educations_Teachers_Attachments_List_Query_ViewModel

    {
        public List<TM_Educations_Teachers_Attachments_Query> TM_Educations_Teachers_Attachments_List_Query_All { get; set; }

    }
    public class TM_Edications_Teacher_ViewModel
    {
        [Key]
        public int Prt_Id { get; set; }
        public int Prt_Gender { get; set; }
        public string Prt_First_Name { get; set; }
        public string Prt_Last_Name { get; set; }
        public string Prt_Person_NationalID { get; set; }
        public string Prt_IDNumber { get; set; }
        public string Prt_FatherName { get; set; }
        public string Prt_Mobile_Tel { get; set; }
        public string Prt_Main_Tel { get; set; }
        public DateTime? Prt_BirthDate { get; set; }
        public string Prt_BirthDate_Text { get; set; }
        public string Prt_Address { get; set; }
        public DateTime Prt_Create_Date { get; set; }
        public string Prt_Creator_User_Id_Fk { get; set; }
        public string Prt_User_FullName { get; set; }
        public int Prt_Country_Id_Fk { get; set; }
        public int Prt_State_Id_Fk { get; set; }
        public int Prt_City_Id_Fk { get; set; }
        public int Prt_Area_Id_Fk { get; set; }
        public string Prt_Country_Name { get; set; }
        public string Prt_State_Name { get; set; }
        public string Prt_City_Name { get; set; }
        public string Prt_Area_Name { get; set; }
        public string Prt_PostCode { get; set; }
        public string Schools { get; set; }
        public string Edications_Degree { get; set; }
        public int? Prt_SubType { get; set; }
        public string Prt_Education { get; set; }
    }
    public class TM_Educations_Calendar_ViewModel
    {
        [Key]
        public int EC_Id { get; set; }
        public DateTime EC_Create_Date { get; set; }
        public string EC_User_Id_Fk { get; set; }
        public string EC_User_Full_Name { get; set; }
        public DateTime? EC_Execution_StartDate { get; set; }
        public string EC_Execution_StartDate_Text { get; set; }
        public DateTime? EC_Execution_EndDate { get; set; }
        public string EC_Execution_EndDate_Text { get; set; }
        public string EC_Execution_StartTime { get; set; }
        public string EC_Execution_EndTime { get; set; }
        public string EC_Execution_WeekDay { get; set; }
        public int? EC_Course_Id_FK { get; set; }
        public string EC_Course_Title { get; set; }
        public int? EC_Teacher_Id_FK { get; set; }
        public string EC_Teacher_FullName { get; set; }
        public int EC_Teaching_Method { get; set; }
        public string EC_Description { get; set; }
        public int EC_Status { get; set; }
        public int EC_Execution_PlaceType { get; set; }
        public int EC_Execution_Place_Id { get; set; }
        public string EC_Execution_Place_Name { get; set; }
        public bool EC_IsDeleted { get; set; }
    }
    public class TM_Request_For_LC_Buy_ViewModel

    {
        [Key]
        public int RLCC_Id { get; set; }
        public DateTime RLCC_Create_Date { get; set; }
        public string RLCC_User_Id_Fk { get; set; }
        public string RLCC_First_Name { get; set; }
        public string RLCC_Last_Name { get; set; }
        public string RLCC_Company_name { get; set; }
        [DisplayFormat(DataFormatString = "{0:0}", ApplyFormatInEditMode = true)]
        public Decimal RLCC_Price { get; set; }
        public string RLCC_Qutation_No { get; set; }
        public int RLCC_Qutation_Id_Fk { get; set; }
        public int RLCC_Status { get; set; }
        public string RLCC_Desc { get; set; }
        public string RLCC_Requester_FullName { get; set; }
        public string RLCC_Check_Result { get; set; }
        public int RLCC_Type { get; set; }
        public DateTime? RLCC_Due_Date { get; set; }
        public DateTime? RLCC_Deposit_Date { get; set; }
        public string RLCC_Due_Date_Text { get; set; }
        public string RLCC_Deposit_Date_Text { get; set; }
        public string RLCC_Openig_Bank { get; set; }
        public string RLCC_Employing_Bank { get; set; }
        public string RLCC_Receipt_No { get; set; }
    }
    public class Employee_ViewModel2
    {
        [Key]
        public int EPT_Id { get; set; }
        public int EPT_Courses_Id_FK { get; set; }
        public long PartyID { get; set; }
        public string Code { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName { get; set; }
        public string NationalID { get; set; }
        public string Mobile { get; set; }
        public int? PE_DepID { get; set; }
        public string Job_Full_Name { get; set; }
        public string PE_UserID { get; set; }
        public double? EPT_Score { get; set; }
        public int EPT_Status { get; set; }
        public string Edu_Course_Title { get; set; }
    }
    public class Party_Training_ViewModel2
    {
        [Key]
        public int EPT_Id { get; set; }
        public DateTime EPT_Create_Date { get; set; }
        public string EPT_User_Id_Fk { get; set; }
        public string UsersFullName { get; set; }
        public int EPT_Party_Id_FK { get; set; }
        public int Prt_Gender { get; set; }
        public string Prt_First_Name { get; set; }
        public string Prt_Last_Name { get; set; }
        public string Prt_Person_NationalID { get; set; }
        public string Prt_Mobile_Tel { get; set; }
        public int EPT_Courses_Id_FK { get; set; }
        public string Edu_Course_Title { get; set; }
        public double? EPT_Score { get; set; }
        public int EPT_Status { get; set; }
        public bool EPT_IsDeleted { get; set; }
    }
    public class TM_Educations_Party_Training_ViewModel

    {
        [Key]
        public int EPT_Id { get; set; }
        public DateTime EPT_Create_Date { get; set; }
        public string EPT_User_Id_Fk { get; set; }
        public string EPT_User_FullName { get; set; }
        public int EPT_Party_Id_FK { get; set; }
        public string EPT_Party_FullName { get; set; }
        public string EPT_Party_ids { get; set; }
        public int EPT_Courses_Id_FK { get; set; }
        public string EPT_Courses_Title { get; set; }
        public double? EPT_Score { get; set; }
        public int EPT_Status { get; set; }
        public bool EPT_IsDeleted { get; set; }
    }

    public class TM_Recruitment_LeadershipTestView
    {
        [Key]
        public string Title { get; set; }
        public double Value { get; set; }
        public string F_Name { get; set; }
        public string L_Name { get; set; }
        public string Code { get; set; }
        public string Test_Date { get; set; }

        public string Pr_Id_Fk { get; set; }
        public string Pr_Name { get; set; }
        public string Pr_LastName { get; set; }
        public int Rec_LeadershipTest_Id { get; set; }
        public double Rec_Pioneering_Leadership { get; set; }
        public double Rec_Commanding_Leadership { get; set; }
        public double Rec_Resolute_Leadership { get; set; }
        public double Rec_Deliberate_Leadership { get; set; }
        public double Rec_Humble_Leadership { get; set; }
        public double Rec_Inclusive_Leadership { get; set; }
        public double Rec_Affirming_Leadership { get; set; }
        public double Rec_Energizing_Leadership { get; set; }
        public string Rec_Result { get; set; }
    }

    public class TM_All_Accident_Type3_ViewModel

    {
        [Key]
        public int Aacc_Id { get; set; }
        public DateTime Aacc_Create_Date { get; set; }
        public string Aacc_User_Id_Fk { get; set; }
        public int? Aacc_Code { get; set; }
        public int Aacc_Type { get; set; }
        public string Aacc_Title { get; set; }
        public string Aacc_Desc { get; set; }
        public string Aacc_FullName { get; set; }
    }
    public class countorderview
    {
        public int tedad { get; set; }
    }
    public class Party_Tel_ViewModel2
    {
        public string Pt_Tel_Type { get; set; }
        public string Pt_Tel_Number { get; set; }
        public string Pt_Description { get; set; }
    }

    public class Party_Address_ViewModel
    {
        public string Address_Type { get; set; }
        public string Address_Text { get; set; }
    }
    public class Party_Address_ViewModel2
    {
        public int? Address_Type_Id_Fk { get; set; }
        public string Address_Type { get; set; }
        public string Address_Text { get; set; }
        public int? Country_Id_Fk { get; set; }
        public string Country_Name { get; set; }
        public int? State_Id_Fk { get; set; }
        public string State_Name { get; set; }
        public int? City_Id_Fk { get; set; }
        public string City_Name { get; set; }
        public int? Area_Id_Fk { get; set; }
        public string Area_Name { get; set; }
        public string PostCode { get; set; }

    }
    public class Party_Address_ViewModel3
    {
        public int PA_Id { get; set; }
        public int PA_Party_Id_Fk { get; set; }
        public string PA_Address_Type { get; set; }
        public string PAT_Title { get; set; }
        public string PA_Address_Text { get; set; }
        public string PA_Creator_User_Id_Fk { get; set; }
        public DateTime PA_Create_Date { get; set; }
        public int PA_FormCode { get; set; }
        public int? PA_Country_Id_Fk { get; set; }
        public string Country_Name { get; set; }
        public int? PA_State_Id_Fk { get; set; }
        public string State_Name { get; set; }
        public int? PA_City_Id_Fk { get; set; }
        public string City_Name { get; set; }
        public int? PA_Area_Id_Fk { get; set; }
        public string Area_Name { get; set; }
        public string PostCode { get; set; }
    }
    public class TM_Customer_Validation_ViewModel4
    {
        [Key]
        public int Cv_ID { get; set; }
        public string Cv_Customer_FullName { get; set; }
        public string CreditExpertFullName { get; set; }
        public string RequestingExpertFullName { get; set; }
        public DateTime? Cv_Receiving_Request_Date { get; set; }
        public DateTime? Cv_Issue_Date { get; set; }
        public DateTime? Cv_Initial_Review_Date { get; set; }
        public string Cv_Validation_Method { get; set; }
        public string UserFullName { get; set; }
        public string Cv_Credit_Visiting_Expert { get; set; }
        public string Cv_Sales_Manager { get; set; }
        public string Cv_Supervisor_Credits { get; set; }
        public string Cv_Manager_Credits { get; set; }
        public int Cv_Status { get; set; }
        public decimal Cv_Credit_Amount { get; set; }
        public string CVS_Title { get; set; }
        public DateTime? Cv_Result_Announcement_Date { get; set; }
    }
    public class Stock_Transportation_Items_ViewModel4
    {
        [Key]
        public string Tra_Company_Name { get; set; }
        public string Tra_Customer_Id { get; set; }
        public string Tra_Customer_Name { get; set; }
        public string Tra_Order_No { get; set; }
        public string Tra_Office_Expert_Name { get; set; }
        public string Tra_Clearance_Expert_Name { get; set; }
        public string Tra_Driver_Name { get; set; }
        public string Tra_Car_Plaque { get; set; }
        public string Tra_Freight_Name { get; set; }
        public decimal Tra_Rent_Price { get; set; }
        public string Tra_Item_Item_Address { get; set; }
        public DateTime? Tra_Exit_From_Stock_Date { get; set; }
        public DateTime? Tra_PossibleEnter_To_Stock_Date { get; set; }
        public string Tra_Store_Name { get; set; }
        public int Tra_Status { get; set; }
    }
    public class TM_Form_Filed_Values_Create_Edit_ViewModel
    {
        [Key]
        public int FFV_Form_Id_Fk { get; set; }
        public int FFV_Form_Field_Id_Fk { get; set; }
        public string values { get; set; }
    }

    public class TM_Form_Filed_Values_ViewModel
    {
        [Key]
        public int FFV_Id { get; set; }
        public DateTime FFV_Create_Date { get; set; }
        public string FFV_User_Id_Fk { get; set; }
        public int FFV_Form_Id_Fk { get; set; }
        public int FFV_Form_Field_Id_Fk { get; set; }
        public int FFV_Priority { get; set; }
        public string FFV_Title { get; set; }
        public int FFV_Value { get; set; }
        public string FFV_Desc { get; set; }
        public bool FFV_IsDeleted { get; set; }
        public string FFV_Field_Color { get; set; }
        public string Creator_Full_Name { get; set; }
        public string Calc_Form_Name { get; set; }
        //public int Selected_FormId_Fk { get; set; } 

    }

    public class TM_Callcenter_Customer_Calls_ViewModel

    {
        [Key]
        public int CCC_Id { get; set; }
        public DateTime CCC_Create_Date { get; set; }
        public string CCC_User_Id_Fk { get; set; }
        public string CCC_Request_Details { get; set; }
        public int CCC_Status { get; set; }
        public int CCC_Type_New_Old_Customer { get; set; }
        public string CCC_Customer_Name { get; set; }
        public string CCC_Customer_Tel { get; set; }
        public int CCC_Customer_Id_Fk { get; set; }
        public string CCC_Sales_User_Id_Fk { get; set; }
        public string CCC_Desc { get; set; }

    }

    public class ReportCustomerValidation_ViewModel
    {
        [Key]
        [Display(Name = "شناسه اعتبارسنجی")]
        public int Cv_ID { get; set; }
        [Display(Name = "نام مشتری")]
        public string Cv_Customer_FullName { get; set; }
        [Display(Name = "نام کارشناس فروش")]
        public string BrokerFullName { get; set; }
        [Display(Name = "شعبه")]
        public string Cv_Branch { get; set; }
        [Display(Name = "تاریخ اعلام نتیجه")]
        public DateTime? Cv_Result_Announcement_Date { get; set; }
        [Display(Name = "میزان اعتبار")]
        public decimal Cv_Credit_Amount { get; set; }
        [Display(Name = "نحوه تسویه")]
        public string CVS_Title { get; set; }
    }

    public class TM_Call_view
    {
        [Key]
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName { get; set; }
        public string Mobile { get; set; }
        public string Tel { get; set; }
        public string Phone { get; set; }
        public string Fax { get; set; }
        public long PartyID { get; set; }
        public long CustomerID { get; set; }
    }
    public class TM_Form_Education_ViewModel
    {
        [Key]
        public int Edu_Id { get; set; }
        public DateTime Edu_CreateDate { get; set; }
        public string Edu_User_Id_Fk { get; set; }
        public string Edu_Text { get; set; }
        public string Edu_HtmlText { get; set; }
        public int Edu_FormCode { get; set; }
        public int Edu_FormId { get; set; }
        public string Edu_Name { get; set; }
        public string Edu_Title { get; set; }

    }
    public class Stock_Transportation_Items_ViewModel5
    {
        [Key]
        public DateTime Tra_Item_Create_Date { get; set; }
        public string Tra_Item_Item_Id { get; set; }
        public string Tra_Item_Item_Name { get; set; }
        public string Tra_Item_Item_Number { get; set; }
        public string Tra_Item_BrokerName { get; set; }
        public string Tra_Item_UnitName { get; set; }
        public string Tra_Item_PartName { get; set; }
        public string Tra_Scale_Weight { get; set; }
        public string Tra_Item_Item_Description { get; set; }
        public string Tra_Item_OrderStatus { get; set; }
        public string Tra_Item_User_FullName { get; set; }
        public string Tra_Clearance_Expert_Name { get; set; }
        public string Tra_Car_Type_Name { get; set; }
        public string Tra_Driver_Name { get; set; }
        public string Tra_Car_Plaque { get; set; }
        public string Tra_Store_Name { get; set; }
        public DateTime? Tra_Exit_From_Stock_Date { get; set; }
        public DateTime? Tra_Enter_To_Stock_Date { get; set; }
        public string Tra_Enter_To_Stock_Time { get; set; }
        public string Tra_Exit_From_Stock_Time { get; set; }
        public string Tra_Item_Item_Address { get; set; }
        public string Tra_Responsible_Clearance_Name { get; set; }
        public string Tra_Store_Description { get; set; }
        public decimal? Tra_Loading_Cost { get; set; }
        public int? Tra_Settlement_Type { get; set; }
    }

    public class TM_Customer_External_Order_ViewModel

    {
        [Key]
        public int Ceo_Id { get; set; }
        public DateTime Ceo_Create_Date { get; set; }
        public int Ceo_Customer_Code { get; set; }
        public int Ceo_Customer_Is_New { get; set; }
        public string Ceo_Customer_Full_Name { get; set; }
        public string Ceo_Customer_Order_Detail { get; set; }
        public string Ceo_Desc { get; set; }
        public int Ceo_Status { get; set; }
        public string Ceo_User_Id_Fk { get; set; }
        public string Ceo_Tel { get; set; }
        public int Ceo_External_Req_Id_Fk { get; set; }
        public int Ceo_Attach_Count { get; set; }
    }
    public class Customer_ViewModel
    {
        [Key]
        public long PartyID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName { get; set; }
        public string NationalID { get; set; }
        public string Mobile { get; set; }
        public string EconomicCode { get; set; }
        public string CompanyName { get; set; }
        public string CustomerNumber { get; set; }
        public string SecondCode { get; set; }
        public string CustomerType { get; set; }
        public int? CountOfBroker { get; set; }
        public string IndustryName { get; set; }
        public string SubIndustryName { get; set; }
        public string PCM_Discription { get; set; }
        public int? PCM_Status1 { get; set; }
        public int? PCM_Status2 { get; set; }
        public int? PCM_Status4 { get; set; }
        public int? PCM_Status5 { get; set; }
        public string status1 { get; set; }
        public string status2 { get; set; }
        public string status3 { get; set; }
        public string status4 { get; set; }
        public string status5 { get; set; }
    }
    public class Customer_Query
    {
        [Key]
        public int PC_ID { get; set; }
        public long PC_PartyID { get; set; }
        public string PC_Discription { get; set; }
        public int? PC_Industry { get; set; }
        public int? PC_SubIndustry { get; set; }
        public string PCM_Discription { get; set; }
        public int? PCM_ID { get; set; }
        public int? PCM_Status1 { get; set; }
        public int? PCM_Status2 { get; set; }
        public int? PCM_Status3 { get; set; }
        public int? PCM_Status4 { get; set; }
        public int? PCM_Status5 { get; set; }
        public int? PC_PurchaseTonnage { get; set; }
        public int? PC_ShoppingInterval { get; set; }
        public int? PC_State_Id { get; set; }
        public int? PC_PartyType { get; set; }
    }
    public class Customer_Query_ViewModel
    {
        [Key]
        public int PC_ID { get; set; }
        public long PC_PartyID { get; set; }
        public string PC_Discription { get; set; }
        public int? PC_Industry { get; set; }
        public int? PC_SubIndustry { get; set; }
        public string AddressText { get; set; }
        public int? PCM_ID { get; set; }
        public string PCM_Discription { get; set; }
        public int? PCM_Status1 { get; set; }
        public int? PCM_Status2 { get; set; }
        public int? PCM_Status3 { get; set; }
        public int? PCM_Status4 { get; set; }
        public int? PCM_Status5 { get; set; }
        public string selectedItems2 { get; set; }
        public string Address { get; set; }
        public string persons { get; set; }
        public int? PC_PurchaseTonnage { get; set; }
        public int? PC_ShoppingInterval { get; set; }
        public int? PC_State_Id { get; set; }
        public int? PC_PartyType { get; set; }
    }
    public class Customer_ViewModel2
    {
        [Key]
        public long PartyID { get; set; }
        public int? CustomerType { get; set; }
    }
    public class Customer_ViewModel3
    {
        [Key]
        public long PartyID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName { get; set; }
        public string NationalID { get; set; }
        public string Mobile { get; set; }
        public string EconomicCode { get; set; }
        public string CompanyName { get; set; }
        public string CustomerNumber { get; set; }
        public string SecondCode { get; set; }
        public string CustomerType { get; set; }
        public string BrokerFullName { get; set; }
        public int? CountOfBroker { get; set; }
        public string PCM_Discription { get; set; }
        public string IndustryName { get; set; }
        public string SubIndustryName { get; set; }
        public int? PCM_Status1 { get; set; }
        public int? PCM_Status2 { get; set; }
        //public int? PCM_Status3 { get; set; }
        public int? PCM_Status4 { get; set; }
        public int? PCM_Status5 { get; set; }
        public string status1 { get; set; }
        public string status2 { get; set; }
        public string status3 { get; set; }
        public string status4 { get; set; }
        public string status5 { get; set; }
        public DateTime? PCM_CreateDate { get; set; }
        public string User_FullName { get; set; }

    }
    public class Customer_ViewModel4
    {
        [Key]
        public long PartyID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName { get; set; }
        public string NationalID { get; set; }
        public string Mobile { get; set; }
        public string EconomicCode { get; set; }
        public string CompanyName { get; set; }
        public string CustomerNumber { get; set; }
        public string SecondCode { get; set; }
        public string CustomerType { get; set; }
        public string PCM_Discription { get; set; }
        public string IndustryName { get; set; }
        public string SubIndustryName { get; set; }
        public int? PCM_Status1 { get; set; }
        public int? PCM_Status2 { get; set; }
        public int? PCM_Status3 { get; set; }
        public string status1 { get; set; }
        public string status2 { get; set; }
        public string status3 { get; set; }
        public string status4 { get; set; }
        public decimal? Cv_Credit_Amount { get; set; }
        public string CVS_Title { get; set; }
        public decimal? list1400 { get; set; }
        public decimal? list1401 { get; set; }
        public decimal? list1402 { get; set; }
        public decimal? list1403 { get; set; }
        public decimal? list1404 { get; set; }
        public int hasbirthday { get; set; }
        public decimal? Totalmandeh { get; set; }
    }
    public class TM_Customer_Validation_Setting_ViewModel
    {
        [Key]
        public int CVS_ID { get; set; }
        public string CVS_Title { get; set; }
        public DateTime CVS_CreateDate { get; set; }
        public string CVS_Creator_User_Id_Fk { get; set; }
        public string CVS_User_FullName { get; set; }
    }
    public class TM_Request_Order_Attachments_ViewModel

    {
        [Key]
        public long Att_Id { get; set; }
        public string Att_File_Name { get; set; }
        public string Att_File_Type { get; set; }
        public string Att_File_Link { get; set; }
        public string Att_Description { get; set; }
        public DateTime Att_Date { get; set; }
        public string Att_User_Id_Fk { get; set; }
        public int Att_Master_Id_Fk { get; set; }

    }
    public class TM_Request_Order_List_Query_ViewModel

    {
        public List<TM_Request_Order_Attachments_Query> TM_Request_Order_Attachments_Query_All { get; set; }

    }
    public class TM_Party_Address_Type_ViewModel
    {
        [Key]
        public int PAT_ID { get; set; }
        public string PAT_Title { get; set; }
        public DateTime PAT_CreateDate { get; set; }
        public string PAT_Creator_User_Id_Fk { get; set; }
        public string PAT_User_FullName { get; set; }
    }
    public class TM_Party_Tel_Type_ViewModel
    {
        [Key]
        public int PTT_ID { get; set; }
        public string PTT_Title { get; set; }
        public DateTime PTT_CreateDate { get; set; }
        public string PTT_Creator_User_Id_Fk { get; set; }
        public string PTT_User_FullName { get; set; }
    }

    public class Rah_Address_Customer
    {
        public string Details { get; set; }
    }
    public class Stock_Transportation_Items_ViewModel6
    {
        [Key]
        public string Tra_Item_Item_Number { get; set; }
    }

    public class Stock_Transportation_Items_ViewModel7
    {
        [Key]
        public string OrderNumber { get; set; }
        public string DeliveryDate { get; set; }
        public string FirstOrderDate { get; set; }
        public string LastOrderDate { get; set; }
        public string FirstQuotationDate { get; set; }
        public string LastQuotationDate { get; set; }
        public string LastSaveQuotationDate { get; set; }
        public string FirstSaveRequestDate { get; set; }
        public string FirstCustomerRequestDate { get; set; }
        public string LastSaveRequestDate { get; set; }
        public string ExitFromStockDate { get; set; }
        public string Tra_Wait_day1 { get; set; }
        public string Tra_Wait_day2 { get; set; }
    }
    public class TM_Request_Advance_Money_ViewModel
    {
        [Key]
        [Display(Name = "شناسه")]
        public int Am_Id { get; set; }
        [Display(Name = "تاریخ ثبت")]
        public DateTime Am_CreateDate { get; set; }
        public string Am_User_Id_Fk { get; set; }
        [Display(Name = "کاربر درخواست کننده")]
        public string Am_User_FullName { get; set; }
        [Display(Name = "شماره داخلی")]
        public string Internal_Phone { get; set; }
        [Display(Name = "مبلغ درخواستی")]
        public Decimal Am_Request_Amount { get; set; }
        [Display(Name = "ماه درخواست")]
        public int Am_Month_Request { get; set; }
        [Display(Name = "توضیحات")]
        public string Am_Description { get; set; }
        public bool Am_IsDeleted { get; set; }
        [Display(Name = "وضعیت")]
        public int Am_Status { get; set; }
    }
    public class Party_Hr_ViewModel
    {
        [Key]
        [Display(Name = "شناسه شخص/شرکت")]
        public long PartyID { get; set; }
        [Display(Name = "نام کامل")]
        public string FullName { get; set; }
        [Display(Name = "کد ملی")]
        public string NationalID { get; set; }
        [Display(Name = "تلفن همراه")]
        public string Mobile { get; set; }
        [Display(Name = "شماره شخص/شرکت")]
        public string Number { get; set; }
        [Display(Name = "تاریخ ایجاد")]
        public DateTime CreationDate { get; set; }
        [Display(Name = "سرنخ")]
        public int party_typeClue { get; set; }
        //[Display(Name = "مشتری (راهکاران)")]
        [Display(Name = "مشتری")]
        public int party_typec { get; set; }
        //[Display(Name = "تامین کننده (راهکاران)")]
        [Display(Name = "تامین کننده")]
        public int party_types { get; set; }
        //[Display(Name = "کارمند (راهکاران)")]
        [Display(Name = "کارمند")]
        public int party_typee { get; set; }
        //[Display(Name = "سایر (راهکاران)")]
        [Display(Name = "سایر")]
        public int party_type { get; set; }
        [Display(Name = "تعداد درخواست")]
        public int? countofsr { get; set; }
        [Display(Name = "تعداد پیش فاکتور")]
        public int? countofq { get; set; }
        [Display(Name = "تعداد حواله")]
        public int? countofo { get; set; }
        [Display(Name = "تعداد فاکتور")]
        public int? countofi { get; set; }
        [Display(Name = "تعداد برگشت از فروش")]
        public int? countofri { get; set; }
        [Display(Name = "تعداد درخواست خرید")]
        public int? countofpr { get; set; }
        [Display(Name = "تعداد فاکتور خرید")]
        public int? countofpri { get; set; }
        [Display(Name = "تعداد برگشت از خرید")]
        public int? countofrpri { get; set; }
        [Display(Name = "فروش 1400")]
        public decimal? list1400 { get; set; }
        [Display(Name = "فروش 1401")]
        public decimal? list1401 { get; set; }
        [Display(Name = "فروش 1402")]
        public decimal? list1402 { get; set; }
        [Display(Name = "فروش 1403")]
        public decimal? list1403 { get; set; }
        [Display(Name = "فروش 1404")]
        public decimal? list1404 { get; set; }
        [Display(Name = "کارشناس فروش")]
        public string SecondCode { get; set; }
        [Display(Name = "تعداد پیش فاکتور سامانه")]
        public int? CountQSamaneh { get; set; }

        //[Display(Name = "مشتری (سامانه)")]
        //public bool? APR_IsCustomer { get; set; }
        //[Display(Name = "تامین کننده (سامانه)")]
        //public bool? APR_IsSupplier { get; set; }
        //[Display(Name = "کارمند (سامانه)")]
        //public bool? APR_IsEmployee { get; set; }
        //[Display(Name = "سایر (سامانه)")]
        //public bool? APR_Isother { get; set; }
    }
    public class TM_OtherParty_Setting_ViewModel
    {
        [Key]
        public int OPS_ID { get; set; }
        public string OPS_Title { get; set; }
        public int OPS_FormID_FK { get; set; }
        public DateTime OPS_Create_Date { get; set; }
        public string OPS_User_Id_Fk { get; set; }
        public string OPS_User_FullName { get; set; }
        public string OPS_Form_FullName { get; set; }
        public int? tedad { get; set; }
    }

    public class TM_Clue_Follow_Up_ViewModel
    {
        [Key]
        public int CFU_Id { get; set; }
        public string CFU_User_Id { get; set; }
        public DateTime CFU_Date { get; set; }
        public int CFU_Status { get; set; }
        public string CFU_Desc { get; set; }
        public int CFU_Last_Record { get; set; }
        public int CFU_Follow_Type { get; set; }
        public int CFU_Party_Rah_Id_Fk { get; set; }
        public int CFU_Party_Main_Id_Fk { get; set; }
        public string CFU_Follower_User_Id_Fk { get; set; }
        public string CFU_Follower_UserName { get; set; }

    }

    public class TM_Clue_Follower_History_List_ViewModel
    {
        public List<TM_Clue_Follow_Up_Query> TM_Clue_Follow_List_Query_All { get; set; }
    }
    public class TM_Stock_Car_ViewModel
    {
        [Key]
        public int SD_Id { get; set; }
        public DateTime SD_CreateDate { get; set; }
        public string SD_User_Id_Fk { get; set; }
        public string SD_User_FullName { get; set; }
        public string SD_Car_Plaque { get; set; }
        public string SD_Car_ID { get; set; }
        public string SD_Stock_User_Id { get; set; }
        public string SD_Stock_User_FullName { get; set; }
    }
    public class TM_Clue_All_Areas_ViewModel
    {
        [Key]
        public int CAA_Id { get; set; }
        public DateTime CAA_Create_Date { get; set; }
        public string CAA_User_Id_Fk { get; set; }
        public string CAA_Area_Name { get; set; }
        public string CAA_Area_Manager_User_Id_Fk { get; set; }
        public int CAA_Code { get; set; }
        public string Full_Name_Creator { get; set; }
        public string Full_Name_Manager { get; set; }
        public int CAA_Commission { get; set; }


    }
    public class TM_Party_Main_ViewModel_final
    {
        [Key]
        public int Prt_Id { get; set; }
        public int Prt_P_C { get; set; }
        public int Prt_Type { get; set; }
        public int Prt_Gender { get; set; }
        public string Prt_First_Name { get; set; }
        public string Prt_Last_Name { get; set; }
        public string Prt_Company_Name { get; set; }
        public string Prt_Person_NationalID { get; set; }
        public string Prt_Company_NationalID { get; set; }
        public string Prt_Nationality { get; set; }
        public string Prt_Religion { get; set; }
        public string Prt_IDNumber { get; set; }
        public string Prt_IDSerial { get; set; }
        public string Prt_FatherName { get; set; }
        public int Prt_BirthPlace_Id_Fk { get; set; }
        public DateTime? Prt_BirthDate { get; set; }
        public DateTime? Prt_IssuanceDate { get; set; }
        public int Prt_IssuancePlace_Id_Fk { get; set; }
        public string Prt_LastModifier_User_Id_Fk { get; set; }
        public DateTime Prt_LastModificationDate { get; set; }
        public string Prt_Mobile_Tel { get; set; }
        public string Prt_Main_Tel { get; set; }
        public string Prt_Office_Tel { get; set; }
        public string Prt_Factory_Tel { get; set; }
        public string Prt_Internal_Tel { get; set; }
        public string Prt_Fax_Tel { get; set; }
        public string Prt_Email { get; set; }
        public string Prt_WebSite { get; set; }
        public int Prt_Post { get; set; }
        public string Prt_Post_Title { get; set; }
        public int Prt_Last_Status { get; set; }
        public int Prt_Industry_Id_Fk { get; set; }
        public int Prt_Sub_Industry_Id_Fk { get; set; }
        public string Prt_Request_Product_Name { get; set; }
        public string Prt_Request_Product_Type { get; set; }
        public int Prt_Country_Id_Fk { get; set; }
        public int Prt_State_Id_Fk { get; set; }
        public int Prt_City_Id_Fk { get; set; }
        public int Prt_Area_Id_Fk { get; set; }
        public string Prt_PostCode { get; set; }
        public string Prt_Address { get; set; }
        public string Prt_Description { get; set; }
        public string Prt_Creator_User_Id_Fk { get; set; }
        public long Prt_By_User_Id_Fk { get; set; }
        public DateTime? Prt_Create_Date { get; set; }
        public string persons { get; set; }
        public string Campains { get; set; }
        public string tels { get; set; }
        public int? Act_Status_His { get; set; }
        public string ActHis_Result { get; set; }
        public string Act_User_Worker_History_Full_Name { get; set; }
        public string ActHis_Worker_User_Id_Fk { get; set; }
        //public string Prt_Show_Name { get; set; }  
        public string Prt_User_First_Name { get; set; }
        public string Prt_User_Last_Name { get; set; }

        public string Branch_Name { get; set; }
        public string List_Tel { get; set; }
        public string Foll_Expert_Full_Name { get; set; }
        public string Foll_Result { get; set; }
        public int? Foll_Status { get; set; }
        public int? Foll_Area_Code { get; set; }
        public int? Foll_Area_Id { get; set; }
        public int? s1 { get; set; }
        public int? s2 { get; set; }
        public int? s3 { get; set; }
        public int? s4 { get; set; }
        public int? s5 { get; set; }
        public int? s6 { get; set; }
        public int? s7 { get; set; }
        public int? s8 { get; set; }
        public int? s9 { get; set; }
        public int? s10 { get; set; }
        public string e1 { get; set; }
        public string e2 { get; set; }
        public string e3 { get; set; }
        public string e4 { get; set; }
        public string e5 { get; set; }
        public string e6 { get; set; }
        public string e7 { get; set; }
        public string e8 { get; set; }
        public string e9 { get; set; }
        public string e10 { get; set; }
        public string PCA_Type_Title { get; set; }
        public string PCA_Reference_Title { get; set; }
        public int? Prt_Call_In_Out { get; set; }


        public DateTime? Move_Date { get; set; }
        public string Move_Customer_Code { get; set; }
        public long? Move_Prt_Id { get; set; }
        public string Move_User_Full_Name { get; set; }
        public string Move_User_Last_Name { get; set; }
    }
    public class TM_Motivational_Sentence_ViewModel

    {

        [Key]
        public int BoSe_Id { get; set; }
        public string BoSe_User_Id_Fk { get; set; }
        public string BoSe_Sentence { get; set; }
        public string BoSe_Book_Name { get; set; }
        public string BoSe_Book_Writer { get; set; }
        public DateTime BoSe_Create_Date { get; set; }
        public int BoSe_Is_Public { get; set; }




    }









    public class TM_Clue_Meeting_List_Query_ViewModel

    {
        public List<TM_All_Meetings_Query> TM_Clue_Meeting_List_Query_All { get; set; }

    }
    public class TM_Clue_Calls_List_Query_ViewModel

    {
        public List<TM_All_Calls_Query> TTM_All_Calls_Query_All { get; set; }

    }

    public class BuyOrderItemList_ViewModel
    {
        [Key]
        public long OrderRef { get; set; }
        public int RowNumber { get; set; }
        public string RefrenceType { get; set; }
        public string RefrenceNumber { get; set; }
        public string PurchasingAgent { get; set; }
        public string Supplier { get; set; }
        public string Broker { get; set; }
        public string UnitName { get; set; }
        public string PartCode { get; set; }
        public string PartName { get; set; }
        public decimal Quantity { get; set; }
        public string OrderStatus { get; set; }
        public string ItemStatus { get; set; }
        public string Description { get; set; }
        public string SupplierAddress { get; set; }
        public decimal NetQuantity { get; set; }
        public long Ins_Office_Expert_Id { get; set; }
        public string Ins_Office_Expert_Name { get; set; }
        public int Ins_DownloadType { get; set; }
        public string Ins_DownloadType_Date { get; set; }
        public int Ins_Status { get; set; }
    }
    public class PrintBuyOrderItemList_ViewModel
    {
        [Key]
        public string Number { get; set; }
        public string OrderDate { get; set; }
        public string Supplier { get; set; }
        public string PurchasingDepartment { get; set; }
        public string Address { get; set; }
        public string Tel { get; set; }
        public string RefrenceNumber { get; set; }
        public string PartCode { get; set; }
        public string PartName { get; set; }
        public decimal Quantity { get; set; }
        public string UnitName { get; set; }
        public string PurchasingAgent { get; set; }
        public string Description { get; set; }
    }
    public class TM_Stock_Inspection_Print_ViewModel
    {
        [Key]
        public int SIP_ID { get; set; }
        public long SIP_BuyOrder_ID_FK { get; set; }
        public DateTime SIP_CreateDate { get; set; }
        public string SIP_User_ID_Fk { get; set; }
        public string SIP_User_FullName { get; set; }
        public int SIP_LastRecord { get; set; }
        public string SIP_FileName { get; set; }
    }
    public class TM_Stock_Inspection_tel_ViewModel
    {
        [Key]
        public DateTime? LastModificationDate { get; set; }
        public string Body { get; set; }
        public string FullName { get; set; }
    }
    public class BuyOrderItemList_ViewModel1
    {
        [Key]
        public string Number { get; set; }
        public DateTime? OrderDate { get; set; }
        public long OrderRef { get; set; }
        public int RowNumber { get; set; }
        public string RefrenceType { get; set; }
        public string RefrenceNumber { get; set; }
        public string PurchasingAgent { get; set; }
        public string Supplier { get; set; }
        public string Broker { get; set; }
        public long? Brokerid { get; set; }
        public string UnitName { get; set; }
        public string PartCode { get; set; }
        public string PartName { get; set; }
        public decimal Quantity { get; set; }
        public string OrderStatus { get; set; }
        public string ItemStatus { get; set; }
        public string Description { get; set; }
        public string SupplierAddress { get; set; }
    }
    public class TM_Stock_Transportation_Setting_ViewModel
    {
        [Key]
        public int Sts_ID { get; set; }
        public long Sts_BrokerID { get; set; }
        public string BrokerName { get; set; }
        public long Sts_Clearance_Expert_Id { get; set; }
        public string ClearanceName { get; set; }
        public DateTime Sts_Create_Date { get; set; }
        public string Sts_User_Id_Fk { get; set; }
        public string stsusername { get; set; }

    }
    public class BuyPrintOrderItemList_ViewModel
    {
        [Key]
        [Display(Name = "شناسه سفارش")]
        public long OrderID { get; set; }
        [Display(Name = "شماره سفارش")]
        public string Number { get; set; }
        [Display(Name = "تاریخ سفارش")]
        public DateTime OrderDate { get; set; }
        [Display(Name = "کارشناس خرید")]
        public string PurchasingAgent { get; set; }
        [Display(Name = "تامین کننده")]
        public string Supplier { get; set; }
        [Display(Name = "کارشناس فروش")]
        public string Broker { get; set; }
        [Display(Name = "واحد رمز تامین")]
        public string Title { get; set; }
        [Display(Name = "آدرس")]
        public string Details { get; set; }
        [Display(Name = "ارسال توسط واحد کنترل کیفی")]
        public bool? SentByQualityControlUnit { get; set; }
        [Display(Name = "شناسه حواله فروش")]
        public long? SalesOrderRef { get; set; }
        [Display(Name = "شماره حواله فروش")]
        public string SalesNumber { get; set; }
        [Display(Name = "زمان آخرین چاپ")]
        public DateTime? SIP_CreateDate { get; set; }
        [Display(Name = "کاربر چاپ")]
        public string SIP_User_FullName { get; set; }
        [Display(Name = "تعداد چاپ")]
        public int? countofprint { get; set; }
        [Display(Name = "متن مکالمه")]
        public string Body { get; set; }
        [Display(Name = "کاربر مکالمه")]
        public string userfullname { get; set; }
        [Display(Name = "زمان ثبت مکالمه")]
        public DateTime? LastModificationDate { get; set; }
        [Display(Name = "تعداد اقلام")]
        public int? countofitem { get; set; }
        [Display(Name = "تعداد اقلام بازرسی شده")]
        public int? countofInspection { get; set; }
        [Display(Name = "تعداد اقلام بازرسی شده ناقص")]
        public int? countofhalfInspection { get; set; }
        [Display(Name = "توضیحات")]
        public string Ins_Description { get; set; }
        [Display(Name = "وضعیت")]
        public int? Ins_OrderStatus { get; set; }
        public int isnew { get; set; }
    }
    public class TM_Stock_Inspection_ViewModel
    {
        [Key]
        [Display(Name = "شناسه")]
        public int Ins_Id { get; set; }
        [Display(Name = "شناسه سفارش")]
        public long? Ins_Order_Id { get; set; }
        [Display(Name = "شماره سفارش")]
        public string Ins_Order_No { get; set; }
        [Display(Name = "تاریخ سفارش")]
        public DateTime? Ins_Order_Date { get; set; }
        [Display(Name = "تامین کننده")]
        public string Ins_Supplier { get; set; }
        [Display(Name = "کارشناس خرید")]
        public string Ins_PurchasingAgent { get; set; }
        [Display(Name = "کارشناس فروش")]
        public string Ins_Broker { get; set; }
        [Display(Name = "شناسه کارشناس ترخیص")]
        public long? Ins_Clearance_Expert_Id { get; set; }
        [Display(Name = "کارشناس ترخیص")]
        public string Ins_Clearance_Expert_Name { get; set; }
        [Display(Name = "آدرس تامین کننده")]
        public string Ins_Supplier_Address { get; set; }
        public int? Ins_Supplier_Country_Id { get; set; }
        public string Ins_Supplier_Country_Name { get; set; }
        public int? Ins_Supplier_State_Id { get; set; }
        public string Ins_Supplier_State_Name { get; set; }
        public int? Ins_Supplier_City_Id { get; set; }
        public string Ins_Supplier_City_Name { get; set; }
        public int? Ins_Supplier_Area_Id { get; set; }
        public string Ins_Supplier_Area_Name { get; set; }
        [Display(Name = "تاریخ ثبت")]
        public DateTime? Ins_Create_Date { get; set; }
        [Display(Name = "شناسه کاربر ثبت کننده")]
        public string Ins_User_Id_Fk { get; set; }
        [Display(Name = "کاربر ثبت کننده")]
        public string Ins_User_FullName { get; set; }
        [Display(Name = "توضیحات")]
        public string Ins_Description { get; set; }
        public bool Ins_IsDeleted { get; set; }
        [Display(Name = "تاریخ چاپ")]
        public DateTime? SIP_CreateDate { get; set; }
        [Display(Name = "تعداد اقلام")]
        public int? countofitem { get; set; }
        [Display(Name = "تعداد اقلام بازرسی شده")]
        public int? countofInspection { get; set; }
        [Display(Name = "تعداد اقلام بازرسی شده ناقص")]
        public int? countofhalfInspection { get; set; }
        [Display(Name = "وضعیت")]
        public int? Ins_OrderStatus { get; set; }
    }
    public class TM_Stock_Inspection_Edit
    {
        [Key]
        public int Ins_Id { get; set; }
        public long? Ins_Order_Id { get; set; }
        public string Ins_Order_No { get; set; }
        public DateTime? Ins_Order_Date { get; set; }
        public string Ins_Order_Date_Text { get; set; }
        public string Ins_Supplier { get; set; }
        public string Ins_PurchasingAgent { get; set; }
        public string Ins_Broker { get; set; }
        public long? Ins_Clearance_Expert_Id { get; set; }
        public string Ins_Clearance_Expert_Name { get; set; }
        public string Ins_Supplier_Address { get; set; }
        public int? Ins_Supplier_Country_Id { get; set; }
        public string Ins_Supplier_Country_Name { get; set; }
        public int? Ins_Supplier_State_Id { get; set; }
        public string Ins_Supplier_State_Name { get; set; }
        public int? Ins_Supplier_City_Id { get; set; }
        public string Ins_Supplier_City_Name { get; set; }
        public int? Ins_Supplier_Area_Id { get; set; }
        public string Ins_Supplier_Area_Name { get; set; }
        public DateTime? Ins_Create_Date { get; set; }
        public string Ins_User_Id_Fk { get; set; }
        public string Ins_User_FullName { get; set; }
        public string Ins_Description { get; set; }
        public bool Ins_IsDeleted { get; set; }
        public string Items { get; set; }
    }
    public class TM_Stock_Inspection_Setting_ViewModel
    {
        [Key]
        public int Sis_ID { get; set; }
        public long Sis_Office_Expert_Id { get; set; }
        public string Sis_Office_Expert_Name { get; set; }
        public DateTime? Sis_Create_Date { get; set; }
        public string Sis_User_Id_Fk { get; set; }
        public string Sis_User_FullName { get; set; }

    }
    public class Countofitem
    {
        public int Countofi { get; set; }
    }
    public class Countofok
    {
        public int Countofi { get; set; }
        public int ok { get; set; }
    }
    public class Account_Inquiry_ViewModel
    {
        public string Cvai_Account_Inquiry { get; set; }
        public string Cvai_Create_Date { get; set; }
    }
    public class TM_Stock_Inspection_Edit2
    {
        [Key]
        public int Ins_Id { get; set; }
        public long? Ins_Order_Id { get; set; }
        public long? Ins_Office_Expert_OldId { get; set; }
        public string Ins_Office_Expert_OldName { get; set; }
        public string Items { get; set; }
    }
    public class TM_Stock_Inspection_Items_ViewModel2
    {
        [Key]
        public int? Ins_Item_RowNumber { get; set; }
        public string Ins_Item_RefrenceType { get; set; }
        public string Ins_Item_RefrenceNumber { get; set; }
        public string Ins_Item_PartName { get; set; }
        public string Ins_Item_UnitName { get; set; }
        public decimal? Ins_Item_Quantity { get; set; }
        public string Ins_Item_OrderStatus { get; set; }
        public string Ins_Item_ItemStatus { get; set; }
        public string Ins_Item_RahDescription { get; set; }
        public int? Ins_Car_Type { get; set; }
        public string Ins_Car_Model { get; set; }
        public string Ins_Owner_Car { get; set; }
        public int? Ins_Freight_Id { get; set; }
        public string Ins_Freight_Name { get; set; }
        public string Ins_Driver_Name { get; set; }
        public string Ins_National_Code { get; set; }
        public string Ins_Car_Plaque { get; set; }
        public string Ins_Driver_Mobile { get; set; }
        public long? Ins_Office_Expert_Id { get; set; }
        public string Ins_Office_Expert_Name { get; set; }
        public string Ins_Inspector_Name { get; set; }
        public int? Ins_DownloadType { get; set; }
        public string Ins_DownloadType_Date { get; set; }
        public decimal? Ins_Item_NetQuantity { get; set; }
        public string Ins_Item_Description { get; set; }
        public int? Ins_ReadyType { get; set; }
        public string Ins_ReadyType_Date { get; set; }
        public int? Ins_ConflictType { get; set; }
        public string Ins_ConflictType_Date { get; set; }
        public int? Ins_InspectorOkType { get; set; }
        public string Ins_InspectorOkType_Date { get; set; }
        public string Ins_ExpertOkType { get; set; }
        public string Ins_ExpertOkType_Date { get; set; }
        public decimal? Ins_Item_OldQuantity { get; set; }
    }
    public class TM_Stock_Inspection_Items_ViewModel
    {
        [Key]
        public int? Ins_Item_RowNumber { get; set; }
        public string Ins_Item_RefrenceType { get; set; }
        public string Ins_Item_RefrenceNumber { get; set; }
        public string Ins_Item_PartName { get; set; }
        public string Ins_Item_UnitName { get; set; }
        public decimal? Ins_Item_Quantity { get; set; }
        public string Ins_Item_OrderStatus { get; set; }
        public string Ins_Item_ItemStatus { get; set; }
        public string Ins_Item_RahDescription { get; set; }
        public int? Ins_Car_Type { get; set; }
        public string Ins_Car_Model { get; set; }
        public string Ins_Owner_Car { get; set; }
        public int? Ins_Freight_Id { get; set; }
        public string Ins_Freight_Name { get; set; }
        public string Ins_Driver_Name { get; set; }
        public string Ins_National_Code { get; set; }
        public string Ins_Car_Plaque { get; set; }
        public string Ins_Driver_Mobile { get; set; }
        public string Ins_Office_Expert_Name { get; set; }
        public long? Ins_Office_Expert_Id { get; set; }
        public string Ins_Inspector_Name { get; set; }
        public int? Ins_DownloadType { get; set; }
        public string Ins_DownloadType_Date { get; set; }
        public decimal? Ins_Item_NetQuantity { get; set; }
        public string Ins_Item_Description { get; set; }
        public int? Ins_ReadyType { get; set; }
        public string Ins_ReadyType_Date { get; set; }
        public int? Ins_ConflictType { get; set; }
        public string Ins_ConflictType_Date { get; set; }
        public int? Ins_InspectorOkType { get; set; }
        public string Ins_InspectorOkType_Date { get; set; }
        public string Ins_ExpertOkType { get; set; }
        public string Ins_ExpertOkType_Date { get; set; }
    }
    public class TM_Stock_Inspection_Items_Query
    {
        [Key]
        public int? Ins_Item_RowNumber { get; set; }
        public string Ins_Item_RefrenceType { get; set; }
        public string Ins_Item_RefrenceNumber { get; set; }
        public string Ins_Item_PartName { get; set; }
        public string Ins_Item_UnitName { get; set; }
        public decimal? Ins_Item_Quantity { get; set; }
        public string Ins_Item_OrderStatus { get; set; }
        public string Ins_Item_ItemStatus { get; set; }
        public string Ins_Item_RahDescription { get; set; }
        public int? Ins_Car_Type { get; set; }
        public string Ins_Car_Model { get; set; }
        public string Ins_Owner_Car { get; set; }
        public int? Ins_Freight_Id { get; set; }
        public string Ins_Freight_Name { get; set; }
        public string Ins_Driver_Name { get; set; }
        public string Ins_National_Code { get; set; }
        public string Ins_Car_Plaque { get; set; }
        public string Ins_Driver_Mobile { get; set; }
        public string Ins_Office_Expert_Name { get; set; }
        public long? Ins_Office_Expert_Id { get; set; }
        public string Ins_Inspector_Name { get; set; }
        public int? Ins_DownloadType { get; set; }
        public DateTime? Ins_DownloadType_Date { get; set; }
        public decimal? Ins_Item_NetQuantity { get; set; }
        public string Ins_Item_Description { get; set; }
        public int? Ins_ReadyType { get; set; }
        public DateTime? Ins_ReadyType_Date { get; set; }
        public int? Ins_ConflictType { get; set; }
        public DateTime? Ins_ConflictType_Date { get; set; }
        public int? Ins_InspectorOkType { get; set; }
        public DateTime? Ins_InspectorOkType_Date { get; set; }
        public string Ins_ExpertOkType { get; set; }
        public DateTime? Ins_ExpertOkType_Date { get; set; }
    }
    public class BuyOrderItemList_Query
    {
        [Key]
        public long OrderRef { get; set; }
        public int RowNumber { get; set; }
        public string RefrenceType { get; set; }
        public string RefrenceNumber { get; set; }
        public string PurchasingAgent { get; set; }
        public string Supplier { get; set; }
        public string Broker { get; set; }
        public string UnitName { get; set; }
        public string PartCode { get; set; }
        public string PartName { get; set; }
        public decimal Quantity { get; set; }
        public string OrderStatus { get; set; }
        public string ItemStatus { get; set; }
        public string Description { get; set; }
        public string SupplierAddress { get; set; }
        public decimal NetQuantity { get; set; }
        public long Ins_Office_Expert_Id { get; set; }
        public string Ins_Office_Expert_Name { get; set; }
        public int Ins_DownloadType { get; set; }
        public DateTime? Ins_DownloadType_Date { get; set; }
        public int Ins_Status { get; set; }
    }

    //new
    public class TM_Suggestion_List_Query_ViewModel
    {
        public List<TM_Suggestions_Query_Dashboard> TM_Suggestion_List_Query_All { get; set; }

    }
    public class TM_Clue_All_Request_Product_Type_ViewModel
    {
        [Key]
        public int CARPT_Id { get; set; }
        public DateTime CARPT_Create_Date { get; set; }
        public string CARPT_User_Id_Fk { get; set; }
        public string CARPT_User_FullName { get; set; }
        public string CARPT_Request_Product_Type_Name { get; set; }
    }

    public class Call_Center_Rahkaran_view
    {
        [Key]
        public long PartyID { get; set; }
        public string FullName { get; set; }
        public string BrokerFullName { get; set; }
        public string BrokerTel { get; set; }
        public long CustomerID { get; set; }
        public string SecondCode { get; set; }
    }

    public class TM_Call_Party_Main_ViewModel
    {
        [Key]
        public int Prt_Id { get; set; }
        public int Prt_P_C { get; set; }
        public int Prt_Type { get; set; }
        public int Prt_Gender { get; set; }
        public string Prt_First_Name { get; set; }
        public string Prt_Last_Name { get; set; }
        public string Prt_Company_Name { get; set; }
        public string Prt_Person_NationalID { get; set; }
        public string Prt_Company_NationalID { get; set; }
        public string Prt_Nationality { get; set; }
        public string Prt_Religion { get; set; }
        public string Prt_IDNumber { get; set; }
        public string Prt_IDSerial { get; set; }
        public string Prt_FatherName { get; set; }
        public int Prt_BirthPlace_Id_Fk { get; set; }
        public DateTime? Prt_BirthDate { get; set; }
        public DateTime? Prt_IssuanceDate { get; set; }
        public int Prt_IssuancePlace_Id_Fk { get; set; }
        public string Prt_LastModifier_User_Id_Fk { get; set; }
        public DateTime Prt_LastModificationDate { get; set; }
        public string Prt_Mobile_Tel { get; set; }
        public string Prt_Main_Tel { get; set; }
        public string Prt_Office_Tel { get; set; }
        public string Prt_Factory_Tel { get; set; }
        public string Prt_Internal_Tel { get; set; }
        public string Prt_Fax_Tel { get; set; }
        public string Prt_Email { get; set; }
        public string Prt_WebSite { get; set; }
        public int Prt_Post { get; set; }
        public string Prt_Post_Title { get; set; }
        public int Prt_Last_Status { get; set; }
        public int Prt_Industry_Id_Fk { get; set; }
        public int Prt_Sub_Industry_Id_Fk { get; set; }
        public string Prt_Request_Product_Name { get; set; }
        public string Prt_Request_Product_Type { get; set; }
        public int Prt_Country_Id_Fk { get; set; }
        public int Prt_State_Id_Fk { get; set; }
        public int Prt_City_Id_Fk { get; set; }
        public int Prt_Area_Id_Fk { get; set; }
        public string Prt_PostCode { get; set; }
        public string Prt_Address { get; set; }
        public string Prt_Description { get; set; }
        public string Prt_Creator_User_Id_Fk { get; set; }
        public long Prt_By_User_Id_Fk { get; set; }
        public DateTime? Prt_Create_Date { get; set; }
        public string persons { get; set; }
        public string Campains { get; set; }
        public string tels { get; set; }
        public string Address { get; set; }
        public int? Act_Status_His { get; set; }
        public string ActHis_Result { get; set; }
        public string Act_User_Worker_History_Full_Name { get; set; }
        public string ActHis_Worker_User_Id_Fk { get; set; }
        public string Prt_User_First_Name { get; set; }
        public string Prt_User_Last_Name { get; set; }
        public string Branch_Name { get; set; }
        public string List_Tel { get; set; }
        public string Foll_Expert_Full_Name { get; set; }
        public string Foll_Result { get; set; }
        public int? Foll_Status { get; set; }
        public int? Foll_Area_Code { get; set; }
        public int? Foll_Area_Id { get; set; }
        public int area_id { get; set; }
        public int area_code { get; set; }
        public string expert_id { get; set; }
        public string Prt_Request_Part { get; set; }
        public int mode { get; set; }
        public int ismove { get; set; }
        public string idsarv { get; set; }
    }

    public class Lead_Sarv_ViewModel
    {
        [Key]
        [Display(Name = "شناسه")]
        public string Prt_Id_sarv { get; set; }
        [Display(Name = "نوع")]
        public int? Prt_P_C { get; set; }
        [Display(Name = "جنسیت")]
        public int? Prt_Gender { get; set; }
        [Display(Name = "نام")]
        public string Prt_First_Name { get; set; }
        [Display(Name = "نام خانوادگی")]
        public string Prt_Last_Name { get; set; }
        [Display(Name = "نام شرکت")]
        public string Prt_Company_Name { get; set; }
        [Display(Name = "منبع سرنخ")]
        public string Prt_Campaign_Title { get; set; }
        [Display(Name = "وضعیت")]
        public string Prt_State_Title { get; set; }
        [Display(Name = "نام کاربر")]
        public string Prt_User_Name { get; set; }
        [Display(Name = "شماره تلفن ها")]
        public string Prt_Tel { get; set; }
        [Display(Name = "تاریخ ایجاد")]
        public DateTime? Prt_Create_Date { get; set; }
        [Display(Name = "کاربر ایجاد کننده")]
        public string Prt_Creator_User_title { get; set; }
        [Display(Name = "سمت")]
        public string Prt_Post_Title { get; set; }
        [Display(Name = "وب سایت")]
        public string Prt_WebSite { get; set; }
        [Display(Name = "تاریخ تولد")]
        public DateTime? Prt_BirthDate { get; set; }
        public string Prt_Sub_Industry_Title { get; set; }
        public string Prt_Industry_Title { get; set; }
        [Display(Name = "زیر صنعت")]
        public string SubIndustryName { get; set; }
        [Display(Name = "صنعت")]
        public string IndustryName { get; set; }
        [Display(Name = "کمپین")]
        public string Prt_Campaign1_Sarv { get; set; }
        [Display(Name = "کمپین سابق")]
        public string Prt_Campaign2_Sarv { get; set; }
        [Display(Name = "ارجاع شده توسط")]
        public string Prt_By_User_title { get; set; }
        [Display(Name = "تاریخ ارجاع")]
        public DateTime? Prt_Referral_Date { get; set; }
        [Display(Name = "توضیحات")]
        public string Prt_Description { get; set; }
        [Display(Name = "نوع محصول درخواستی")]
        public string Prt_Request_Product_Type { get; set; }
        [Display(Name = "نتیجه")]
        public string Prt_Result { get; set; }
        [Display(Name = "تاریخ تخصیص")]
        public DateTime? Prt_Allocation_Date { get; set; }
        [Display(Name = "آدرس")]
        public string Prt_Address_Sarv { get; set; }
        [Display(Name = "کاربر آهن پرایس-کاربر تیغ اره-کاربر دستگاه اره - کاربر آزمایشگاه")]
        public string Prt_User_Ahanprice_bladeSaw_Saw_Laboratory { get; set; }
        [Display(Name = "ایمیل")]
        public string Prt_Email { get; set; }
        [Display(Name = "انتقال داده شده")]
        public int? Prt_IsMove { get; set; }
    }

    public class TM_Borrowed_Books_Records_ViewModel

    {
        [Key]
        public int BBR_Id { get; set; }
        public DateTime BBR_Create_Date { get; set; }
        public string BBR_User_Id_Fk { get; set; }
        public string BBR_Reciver_User_Id_Fk { get; set; }
        public DateTime BBR_Get_Book_Date { get; set; }
        public int BBR_Borrow_Day_Count { get; set; }
        public DateTime BBR_Return_Book_Date { get; set; }
        public DateTime BBR_Deadline_Start_Date { get; set; }
        public DateTime BBR_Deadline_End_Date { get; set; }
        public int Edu_Book_Count { get; set; }
        public DateTime BBR_Real_Return_Date { get; set; }
        public string BBR_Returner_User_Id_Fk { get; set; }
        public string User_FullName { get; set; }
    }
    public class TM_Education_Book_Indexes_ViewModel

    {
        [Key]
        public int BI_Id { get; set; }
        public DateTime BI_Create_Date { get; set; }
        public string BI_User_Id_Fk { get; set; }
        public string BI_Book_Index_Title { get; set; }
        public string BI_Book_Index_Description { get; set; }
        public string BI_Book_Index_Cases { get; set; }
        public string BI_Description { get; set; }
        public string BI_FullName { get; set; }


    }
    public class TM_AllSalesManager_ViewModel
    {
        [Key]
        public int SM_ID { get; set; }
        public DateTime SM_CreateDate { get; set; }
        public string SM_UserId_Fk { get; set; }
        public string SM_User_FullName { get; set; }
        public string SM_Creator_User_Id_Fk { get; set; }
        public string SM_Creator_User_FullName { get; set; }
    }
    public class TM_WebSite_Task_ViewModel
    {
        [Key]
        public int Wt_Id { get; set; }
        public DateTime Wt_Create_Date { get; set; }
        public string Wt_User_Id_Fk { get; set; }
        public string Wt_User_FullName { get; set; }
        public string Wt_Subject { get; set; }
        public string Wt_Description { get; set; }
        public DateTime? Wt_End_Date { get; set; }
        public string Wt_End_Date_Text { get; set; }
        public string Wt_EndUser_Id_Fk { get; set; }
        public string Wt_EndUser_FullName { get; set; }
        public string Wt_Url { get; set; }
        public int Wt_Group { get; set; }
        public int Wt_Status { get; set; }
        public bool Wt_IsDeleted { get; set; }
    }
    public class TM_WebSite_Task_Attachments_List_Query_ViewModel
    {
        public List<TM_WebSite_Task_Attachments_Query> TM_WebSite_Task_Attachments_List_Query_All { get; set; }
    }
    public class Inspection_ViewModel2
    {
        [Key]
        public string OrderNumber { get; set; }
        public string OrderDate { get; set; }
        public string CustomerNumber { get; set; }
        public string CustomerName { get; set; }
        public string BrokerName { get; set; }
        public string CustomerAddress { get; set; }
        public string QuotationNumber { get; set; }
        public string EconomicCode { get; set; }
        public string ZipCode { get; set; }
        public string CustomerPhone { get; set; }
        public string StoreName { get; set; }
        public int RowNumber { get; set; }
        public string PartCode { get; set; }
        public string partName { get; set; }
        public string UnitName { get; set; }
        public decimal ItemQuantity { get; set; }
        public string ItemDescription { get; set; }
        public long OrderID { get; set; }
        public string PaymentAgreement { get; set; }
    }

    public class BuyOrderItemList_ViewModel2
    {
        [Key]
        public long OrderRef { get; set; }
        public int RowNumber { get; set; }
        public string RefrenceType { get; set; }
        public string RefrenceNumber { get; set; }
        public string PurchasingAgent { get; set; }
        public string Supplier { get; set; }
        public string Broker { get; set; }
        public string UnitName { get; set; }
        public string PartCode { get; set; }
        public string PartName { get; set; }
        public decimal Quantity { get; set; }
        public string OrderStatus { get; set; }
        public string ItemStatus { get; set; }
        public string Description { get; set; }
        public string SupplierAddress { get; set; }
    }
    public class Account_Sarv_ViewModel
    {
        [Key]
        [Display(Name = "شناسه")]
        public string Account_ID_Sarv { get; set; }
        [Display(Name = "نوع")]
        public int? Account_P_C { get; set; }
        [Display(Name = "جنسیت")]
        public int? Account_Gender { get; set; }
        [Display(Name = "نام")]
        public string Account_First_Name { get; set; }
        [Display(Name = "نام خانوادگی")]
        public string Account_Last_Name { get; set; }
        [Display(Name = "نام شرکت")]
        public string Account_Company_Name { get; set; }
        [Display(Name = "نام کاربر")]
        public string Account_User_Name { get; set; }
        [Display(Name = "شماره تلفن ها")]
        public string Account_Tel { get; set; }
        [Display(Name = "تاریخ ایجاد")]
        public DateTime? Account_Create_Date { get; set; }
        [Display(Name = "کاربر ایجاد کننده")]
        public string Account_Creator_User_title { get; set; }
        [Display(Name = "وب سایت")]
        public string Account_WebSite { get; set; }
        [Display(Name = "تاریخ تولد")]
        public DateTime? Account_BirthDate { get; set; }
        public int? Account_Sub_Industry_Id_Fk { get; set; }
        public int? Account_Industry_Id_Fk { get; set; }

        [Display(Name = "زیر صنعت")]
        public string SubIndustryName { get; set; }
        [Display(Name = "صنعت")]
        public string IndustryName { get; set; }
        [Display(Name = "ارجاع شده توسط")]
        public string Account_By_User_title { get; set; }
        [Display(Name = "تاریخ ارجاع")]
        public DateTime? Account_Referral_Date { get; set; }
        [Display(Name = "توضیحات")]
        public string Account_Description { get; set; }
        [Display(Name = "نوع محصول درخواستی")]
        public int? Account_Request_Product_Type { get; set; }
        [Display(Name = "کد مشتری")]
        public string Account_Code_Customer { get; set; }
        [Display(Name = "شناسه شخص/شرکت")]
        public string Account_ID_Party { get; set; }
        [Display(Name = "شناسه مشتری")]
        public string Account_ID_Customer { get; set; }
        [Display(Name = "شماره ملی / شناسه ملی")]
        public string Account_IDNumber { get; set; }
        [Display(Name = "شماره ثبت")]
        public string Account_Registration_Number { get; set; }
        [Display(Name = "کد اقتصادی")]
        public string Account_Economic_Code { get; set; }
        [Display(Name = "آدرس")]
        public string Account_Address_Sarv { get; set; }
        [Display(Name = "کاربر آهن پرایس-کاربر تیغ اره-کاربر تیغه - کاربر آزمایشگاه-پارس غدیر")]
        public string Account_User_Ahanprice_bladeSaw_Saw_Laboratory_Parsghadir { get; set; }
        [Display(Name = "ایمیل")]
        public string Account_Email { get; set; }
        [Display(Name = "انتقال داده شده")]
        public int? Account_IsMove { get; set; }
    }
    public class TM_EntityConversation_ViewModel
    {
        [Key]
        public int EC_Id { get; set; }
        public int EC_FormCode { get; set; }
        public string EC_FormName { get; set; }
        public int EC_RecordId { get; set; }
        public string EC_UserId_Fk { get; set; }
        public string EC_User_FullName { get; set; }
        public DateTime EC_CreationDate { get; set; }
        public string EC_Body { get; set; }
        public string EC_ForUserId_Fk { get; set; }
        public string EC_ForUser_FullName { get; set; }
    }
    public class Calls_Sarv_ViewModel
    {
        [Key]
        public string Calls_ID_Sarv { get; set; }
        public string Calls_Subject { get; set; }
        public int Calls_State { get; set; }
        public string Calls_Time { get; set; }
        public DateTime Calls_Date { get; set; }
        public string Calls_Parent_Type { get; set; }
        public string Calls_Parent_ID { get; set; }
        public string Calls_Parent_Name { get; set; }
        public int Calls_Duration { get; set; }
        public DateTime Calls_Create_Date { get; set; }
        public string Calls_Creator { get; set; }
        public string Calls_Description { get; set; }
        public string Calls_User_Title { get; set; }
    }
    public class Meeting_Sarv_ViewModel
    {
        [Key]
        public string Meeting_ID_Sarv { get; set; }
        public string Meeting_Subject { get; set; }
        public string Meeting_Parent_Type { get; set; }
        public string Meeting_Parent_ID { get; set; }
        public string Meeting_Parent_Name { get; set; }
        public string Meeting_Description { get; set; }
        public int Meeting_State { get; set; }
        public string Meeting_Location { get; set; }
        public string Meeting_Creator { get; set; }
        public string Meeting_User_Title { get; set; }
        public string Meeting_Time { get; set; }
        public DateTime Meeting_Date { get; set; }
        public int Meeting_Hours { get; set; }
        public int Meeting_Minutes { get; set; }
        public DateTime Meeting_Create_Date { get; set; }

    }
    public class Contact_Sarv_ViewModel
    {
        [Key]
        [Display(Name = "شناسه")]
        public string Contact_ID_sarv { get; set; }
        [Display(Name = "شناسه حساب")]
        public string Contact_Account_ID_sarv { get; set; }
        [Display(Name = "نوع")]
        public int? Contact_P_C { get; set; }
        [Display(Name = "نام")]
        public string Contact_First_Name { get; set; }
        [Display(Name = "نام خانوادگی")]
        public string Contact_Last_Name { get; set; }
        [Display(Name = "نام شرکت")]
        public string Contact_Company_Name { get; set; }
        [Display(Name = "نام کاربر")]
        public string Contact_User_Name { get; set; }
        [Display(Name = "شماره تلفن ها")]
        public string Contact_Tel { get; set; }
        [Display(Name = "تاریخ ایجاد")]
        public DateTime? Contact_Create_Date { get; set; }
        [Display(Name = "کاربر ایجاد کننده")]
        public string Contact_Creator_User_title { get; set; }
        [Display(Name = "وب سایت")]
        public string Contact_WebSite { get; set; }
        [Display(Name = "تاریخ تولد")]
        public DateTime? Contact_BirthDate { get; set; }
        [Display(Name = "توضیحات")]
        public string Contact_Description { get; set; }
        [Display(Name = "پست")]
        public string Contact_Post_Title { get; set; }
        [Display(Name = "شماره شناسنامه")]
        public string Contact_IDNumber { get; set; }
        [Display(Name = "کمپین")]
        public string Contact_Campaign_Title { get; set; }
        [Display(Name = "آدرس")]
        public string Contact_Address_Sarv { get; set; }
        [Display(Name = "ایمیل")]
        public string Contact_Email { get; set; }
        [Display(Name = "انتقال داده شده")]
        public int? Contact_IsMove { get; set; }
        [Display(Name = "نام مشتری")]
        public string Account_First_Name { get; set; }
        [Display(Name = "نام خانوادگی مشتری")]
        public string Account_Last_Name { get; set; }
        [Display(Name = "نام شرکت مشتری")]
        public string Account_Company_Name { get; set; }
    }
    public class TM_Call_view2
    {
        [Key]
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName { get; set; }
        public string Mobile { get; set; }
        public string Tel { get; set; }
        public string Phone { get; set; }
        public string Fax { get; set; }
        public long PartyID { get; set; }
        public long CustomerID { get; set; }
        public string SecondCode { get; set; }
    }
    public class Note_Sarv_ViewModel
    {
        [Key]
        [Display(Name = "شناسه")]
        public string Note_ID_Sarv { get; set; }
        [Display(Name = "موضوع")]
        public string Note_Subject { get; set; }
        [Display(Name = "پیوست")]
        public string Note_Attach { get; set; }
        [Display(Name = "نام کاربر")]
        public string Note_User_Title { get; set; }
        [Display(Name = "شناسه والد")]
        public string Note_Parent_ID { get; set; }
        [Display(Name = "تاریخ ایجاد")]
        public DateTime? Note_Create_Date { get; set; }
        [Display(Name = "کاربر ایجاد کننده")]
        public string Note_Creator_User_title { get; set; }
        [Display(Name = "مرتبط با")]
        public string Note_Parent_Type { get; set; }
        [Display(Name = "مرتبط با")]
        public string extra_details { get; set; }
        [Display(Name = "توضیحات")]
        public string Note_Description { get; set; }
    }
    public class TM_Notes_ViewModel
    {
        [Key]
        public int TN_ID { get; set; }
        public int TN_Customer_Type { get; set; }
        public string TN_Customer_Code { get; set; }
        public string TN_Customer_FullName { get; set; }
        public string TN_Subject { get; set; }
        public string TN_Description { get; set; }
        public DateTime TN_Create_Date { get; set; }
        public string TN_Creator_User { get; set; }
        public string TN_Creator_User_FullName { get; set; }
        public bool TN_IsDeleted { get; set; }
    }
    public class TM_Notes_Attachments_List_Query_ViewModel

    {
        public List<TM_Notes_Attachments_Query> TM_Notes_Attachments_List_Query_All { get; set; }

    }

    public class TM_Party_Main_ViewModel_final_pagging
    {
        public List<TM_Party_Main_ViewModel_final> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class Customer_ViewModel1
    {
        [Key]
        public long PartyID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string CompanyName { get; set; }
    }
    public class reporttable_ViewModel

    {
        public List<reporttable> reporttable { get; set; }

    }
    public class reporttable_ViewModel2

    {
        public List<reporttable2> reporttable2 { get; set; }

    }
    public class reporttable_ViewModel3

    {
        public List<reporttable3> reporttable3 { get; set; }

    }
    public class TM_Customer_Follow_Up_Excel_Import_ViewModel2
    {
        [Key]
        public int CFE_Id { get; set; }
        public string CFE_Customer_Code { get; set; }
        public string CFE_R { get; set; }
        public string CFE_F { get; set; }
        public string CFE_M { get; set; }
        public string CFE_Garde { get; set; }
        public string CFE_CLV { get; set; }
        public string CFE_CLV_Level { get; set; }
        public string CFE_Prob_Alive { get; set; }
        public string CFE_Customer_Category { get; set; }
        public string CFE_Customer_Name { get; set; }
        public string CFE_Broker_Name { get; set; }
        public string CFE_Manager_Name { get; set; }
        public string CFE_Supervisor_Name { get; set; }


        public int? SSR_First_Status_1 { get; set; }
        public DateTime? SSR_Create_Date_1 { get; set; }
        public int? SSR_Second_Status_2 { get; set; }
        public DateTime? SSR_Create_Date_2 { get; set; }
        public int? SSR_First_Status_3 { get; set; }
        public DateTime? SSR_Create_Date_3 { get; set; }



    }
    public class TM_Customer_Follow_Up_Excel_Import_ViewModel
    {
        [Key]
        public int CFE_Id { get; set; }
        public string CFE_Customer_Code { get; set; }
        public string CFE_Customer_Name { get; set; }
        public string CFE_Customer_Rahkaran_Customer_Id_Fk { get; set; }
        public string CFE_Cutomer_Rahkaran_Party_Id_Fk { get; set; }
        public string CFE_Expert_Sales_Name { get; set; }
        public string CFE_Expert_Sales_User_Id_Fk { get; set; }
        public string CFE_Expert_Sales_Manager_Name { get; set; }
        public string CFE_Expert_Sales_Manager_User_Id_Fk { get; set; }
        public string CFE_R { get; set; }
        public string CFE_F { get; set; }
        public string CFE_M { get; set; }
        public string CFE_Garde { get; set; }
        public string CFE_CLV { get; set; }
        public string CFE_P_Alive { get; set; }
        public string CFE_Customer_Class { get; set; }
        public string CFE_Final_Status { get; set; }
        public string CFE_Final_Status_Value { get; set; }
        public string CFE_Season_Quality_Rate { get; set; }
        public string CFE_Support_Expert_Name { get; set; }
        public string CFE_Support_Expert_User_Id_Fk { get; set; }

        public string CFE_Supervisor_Full_Name { get; set; }


    }
    public class TM_Adver_Gifts_ViewModel
    {
        [Key]
        public int RT_Id { get; set; }
        public DateTime RT_Create_Date { get; set; }
        public string RT_Create_User_Id { get; set; }
        public string RT_Name { get; set; }
        public string RT_Description { get; set; }
        public int RT_Degree { get; set; }
        public bool RT_Show { get; set; }
        public string RT_User_FullName { get; set; }
        public decimal? RT_Price { get; set; }
        public bool RT_IsDeleted { get; set;}
    }
    public class Request_For_Gifts_Agent_ViewModel
    {
        [Key]
        public string RGA_FullName { get; set; }
        public string RGA_Post { get; set; }
        public string RGA_Tel { get; set; }
        public string RGA_Gift_Name { get; set; }
        public int RGA_Gift_Count { get; set; }
        public string RGA_Description { get; set; }
        public int? RGA_Gift_Id_Fk { get; set; }
    }
    public class TM_Request_For_Gifts_ViewModel
    {
        [Key]
        public int RG_Id { get; set; }
        public DateTime RG_Create_Date { get; set; }
        public string RG_User_Id_Fk { get; set; }
        public string RG_User_FullName { get; set; }
        public int RG_Part_TypeId { get; set; }
        public string RG_Part_TypeName { get; set; }
        public long RG_Part_Id { get; set; }
        public string RG_Part_FullName { get; set; }
        public int? RG_SendType { get; set; }
        public int RG_Status { get; set; }
        public string RG_Desc { get; set; }
        public DateTime? RG_SendDate { get; set; }
        public string RG_SendDate_Text { get; set; }
        public int? RG_ReasonRequest_Id_Fk { get; set; }
        public int? RG_Address_Type { get; set; }
        public string PAT_Title { get; set; }
        public int? RG_Country_Id_Fk { get; set; }
        public string Country_Name { get; set; }
        public int? RG_State_Id_Fk { get; set; }
        public string State_Name { get; set; }
        public int? RG_City_Id_Fk { get; set; }
        public string City_Name { get; set; }
        public int? RG_Area_Id_Fk { get; set; }
        public string Area_Name { get; set; }
        public string RG_PostCode { get; set; }
        public bool RG_IsDeleted { get; set; }
        public string persons { get; set; }
        public string RG_Address { get; set; }
        public string RG_AgentList { get; set; }
        public string RG_GiftList { get; set; }
        public string RG_Admin_Id_Fk { get; set; }
        public string RG_Broker_Id_Fk { get; set; }
        public string RG_Broker_Full_Name { get; set; }
        public int? RG_Customer_Comment { get; set; }
        public string RG_Customer_Comment_Description { get; set; }
        public string RG_Agent_Tel_List { get; set; }
        public decimal? RG_Price_List { get; set; }
        public int? RG_Part_Id_Fk { get; set; }
        public string RG_Part_Name { get; set; }
        public decimal? RG_Send_Price { get; set; }
        public int? RG_Branch_Id_Fk { get; set; }
        public string RG_Branch_Name { get; set; }
        public int? RG_Company_Id_Fk { get; set; }
        public string RG_Company_Name { get; set; }
        public string RG_Sender_Employee { get; set; }
        public string Sender_FullName { get; set; }
    }
    public class LRFM_ViewModel
    {
        public int? L { get; set; }
        public int? R { get; set; }
        public int? F { get; set; }
        public decimal? M { get; set; }
    }

    public class CustomerRFM_ViewModel
    {
        [Display(Name = "فاصله از آخرین خرید")]
        public float Recency { get; set; }
        [Display(Name = "تعداد خرید")]
        public float Frequency { get; set; }
        [Display(Name = "جمع مبالغ خرید")]
        public float Monetary { get; set; }

        public float RecencyScore => 1.0f / (Recency + 1); // کوچکتر بودن Recency بهتر است
    }
    public class ClusterPrediction_ViewModel
    {
        //[ColumnName("PredictedLabel")]
        [ColumnName("PredictedLabel")]
        [Key]

        public uint ClusterId { get; set; }

        public float[] Distance { get; set; }
    }
    public class CustomerClusterResult_ViewModel
    {
        [Key]
        [Display(Name = "فاصله از آخرین خرید")]
        public float Recency { get; set; }
        public float Recency2 { get; set; }
        [Display(Name = "تعداد خرید")]
        public float Frequency { get; set; }
        [Display(Name = "جمع مبالغ خرید")]
        public float Monetary { get; set; }
        public uint ClusterId { get; set; }
        public string ClusterName { get; set; }
        public float RecencyScore => 1.0f / (Recency + 1);
    }

    public class Sug_AI_ViewModel
    {
        public string Comment { get; set; }

    }
    public class Sug_AI_Result_ViewModel
    {
        [Key]
        public uint ClusterId { get; set; }
        public string ClusterName { get; set; }
        public string Comment { get; set; }

    }

    public class TM_Customer_Supervisor_Expert_ViewModel
    {
        [Key]
        public int CSE_Id { get; set; }
        public DateTime CSE_Create_Date { get; set; }
        public string CSE_User_Id_Fk { get; set; }
        public string CSE_Supervisor_User_Id_Fk { get; set; }
        public string CSE_Expert_User_Id_Fk { get; set; }
        public int CSE_Last_Record { get; set; }
        public string CSE_Supervisor_FullName { get; set; }
        public string CSE_Expert_FullName { get; set; }
        public string CSE_Creator_FullName { get; set; }
        public string CSE_Expert_Names { get; set; }
    }
    public class Clue_Aggregation_ViewModel
    {
        [Key]
        public int Prt_Id { get; set; }
        public int Prt_P_C { get; set; }
        public int Prt_Gender { get; set; }
        public string Prt_First_Name { get; set; }
        public string Prt_Last_Name { get; set; }
        public string Prt_Company_Name { get; set; }
        public string Prt_Post_Title { get; set; }
        public int Prt_Last_Status { get; set; }
        public string Prt_Email { get; set; }
        public string Prt_WebSite { get; set; }
        public string Prt_Request_Product_Name { get; set; }
        public string Prt_Request_Product_Type { get; set; }
        public int Prt_Industry_Id_Fk { get; set; }
        public string IndustryName { get; set; }
        public int Prt_Sub_Industry_Id_Fk { get; set; }
        public string SubIndustryName { get; set; }
        public long Prt_By_User_Id_Fk { get; set; }
        public string FullName { get; set; }
        public string Prt_Description { get; set; }
    }

    public class Clue_Aggregation_ViewModel2
    {
        [Key]
        public int Prt_Id { get; set; }
        public int Prt_P_C { get; set; }
        public int Prt_Type { get; set; }
        public int Prt_Gender { get; set; }
        public string Prt_First_Name { get; set; }
        public string Prt_Last_Name { get; set; }
        public string Prt_Company_Name { get; set; }
        public string Prt_Person_NationalID { get; set; }
        public string Prt_Company_NationalID { get; set; }
        public string Prt_Nationality { get; set; }
        public string Prt_Religion { get; set; }
        public string Prt_IDNumber { get; set; }
        public string Prt_IDSerial { get; set; }
        public string Prt_FatherName { get; set; }
        public int Prt_BirthPlace_Id_Fk { get; set; }
        public DateTime? Prt_BirthDate { get; set; }
        public DateTime? Prt_IssuanceDate { get; set; }
        public int Prt_IssuancePlace_Id_Fk { get; set; }
        public string Prt_LastModifier_User_Id_Fk { get; set; }
        public DateTime Prt_LastModificationDate { get; set; }
        public string Prt_Mobile_Tel { get; set; }
        public string Prt_Main_Tel { get; set; }
        public string Prt_Office_Tel { get; set; }
        public string Prt_Factory_Tel { get; set; }
        public string Prt_Internal_Tel { get; set; }
        public string Prt_Fax_Tel { get; set; }
        public string Prt_Email { get; set; }
        public string Prt_WebSite { get; set; }
        public int Prt_Post { get; set; }
        public string Prt_Post_Title { get; set; }
        public int Prt_Last_Status { get; set; }
        public int Prt_Industry_Id_Fk { get; set; }
        public int Prt_Sub_Industry_Id_Fk { get; set; }
        public string Prt_Request_Product_Name { get; set; }
        public string Prt_Request_Product_Type { get; set; }
        public int Prt_Country_Id_Fk { get; set; }
        public int Prt_State_Id_Fk { get; set; }
        public int Prt_City_Id_Fk { get; set; }
        public int Prt_Area_Id_Fk { get; set; }
        public string Prt_PostCode { get; set; }
        public string Prt_Address { get; set; }
        public string Prt_Description { get; set; }
        public string Prt_Creator_User_Id_Fk { get; set; }
        public long Prt_By_User_Id_Fk { get; set; }
        public DateTime? Prt_Create_Date { get; set; }
        public string persons { get; set; }
        public string Campains { get; set; }
        public string tels { get; set; }
        public string Address { get; set; }
        public int? Act_Status_His { get; set; }
        public string ActHis_Result { get; set; }
        public string Act_User_Worker_History_Full_Name { get; set; }
        public string ActHis_Worker_User_Id_Fk { get; set; }
        //public string Prt_Show_Name { get; set; }  
        public string Prt_User_First_Name { get; set; }
        public string Prt_User_Last_Name { get; set; }

        public string Branch_Name { get; set; }
        public string List_Tel { get; set; }
        public string Foll_Expert_Full_Name { get; set; }
        public string Foll_Result { get; set; }
        public int? Foll_Status { get; set; }
        public int? Foll_Area_Code { get; set; }
        public int? Foll_Area_Id { get; set; }
        public int? Prt_Call_In_Out { get; set; }
        public string Prt_Request_Part { get; set; }
        public string AggregationId { get; set; }

    }

    public class TM_Request_Organizitional_Incident_Attachments_List_Query_ViewModel

    {
        public List<TM_Request_Organizitional_Incident_Attachments_Query> TM_Request_Organizitional_Incident_Attachments_Query_All { get; set; }

    }
    //public class TM_Request_Organizitional_Incident_ViewModel
    //{
    //    [Key]
    //    public int Sug_Id { get; set; }
    //    public DateTime Sug_Create_Date { get; set; }
    //    public string Sug_User_Id_Fk { get; set; }
    //    public int Sug_dep_Id_Fk { get; set; }
    //    public string Sug_Subject { get; set; }
    //    public string Sug_Body { get; set; }
    //    public string Sug_Type_Id { get; set; }
    //    public string Sug_Type_Text { get; set; }
    //    public int Sug_For_Dep_Id { get; set; }
    //    public string User_Full_Name { get; set; }
    //    public string Creator_Full_Name { get; set; }
    //    public string To_Full_Name { get; set; }


    //    public string Sug_Create_Date_Text { get; set; }
    //    public int Sug_No { get; set; }
    //    public int Sug_Status { get; set; }
    //    public string Sug_Creator_User_Id_Fk { get; set; }
    //    public string Sug_Creator_User_Text_Fk { get; set; }
    //    public string Sug_To_User_Id_Fk { get; set; }
    //    public string Sug_To_User_Text_Fk { get; set; }
    //    public string Sug_Status_Reason { get; set; }
    //    public int? Act_Status_His { get; set; }
    //    public string ActHis_Result { get; set; }
    //    public string Act_User_Worker_History_Full_Name { get; set; }
    //    public string ActHis_Worker_User_Id_Fk { get; set; }

    //    public long? Sug_Reward { get; set; }
    //    public int Sug_Sussestion_Criticism_Type { get; set; }


    //    public string Sug_Expert_Analysis { get; set; }
    //    public string Sug_Ai_Analysis { get; set; }
    //    public string Code_Department_Name { get; set; }

    //}

    public class List_Kala2
    {
        public long PartID { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Unit { get; set; }
    }
    public class Request_For_Foreign_Buy_Items_viewmodel
    {
        [Key]
        public int FBI_Product_Id_Fk { get; set; }
        public string FBI_Product_Code { get; set; }
        public string FBI_Product_Name { get; set; }
        public string FBI_Unit { get; set; }
        public int FBI_Quantity { get; set; }
        public double? FBI_Weigth { get; set; }
        public string FBI_Desc { get; set; }
        public int FBI_Type { get; set; }
        public string FBI_Type_Title { get; set; }
        public int FBI_Status { get; set; }
    }
    public class TM_Request_For_Foreign_Buy_ViewModel
    {
        [Key]
        public int RFB_Id { get; set; }
        public DateTime? RFB_Create_Date { get; set; }
        public string RFB_Creator_User_Id_Fk { get; set; }
        public string RFB_Creator_User_FullName { get; set; }
        public int? RFB_Branch_Id_Fk { get; set; }
        public string RFB_Branch_Name { get; set; }
        public int? RFB_Company_Id_Fk { get; set; }
        public string RFB_Company_Name { get; set; }
        public string RFB_Desc { get; set; }
        public string parts { get; set; }


        public string RFB_Invoice_No { get; set; }
        public DateTime? RFB_Invoice_Date { get; set; }
        public DateTime? RFB_Delivery_Date { get; set; }
        public string RFB_Invoice_Date_Text { get; set; }
        public string RFB_Delivery_Date_Text { get; set; }
        public string RFB_Seller_Name { get; set; }
        public string RFB_Company_Rciver_Name { get; set; }
        public string RFB_Person_Giver_Name { get; set; }
        public string RFB_Reciver_Tel_No { get; set; }
        public string RFB_Reciver_Address { get; set; }
        public int? RFB_Port_Of_Loading { get; set; }
        public int? RFB_Port_Of_Delivery { get; set; }
        public int? RFB_HS_Code { get; set; }
        public string RFB_Bill_Landing_Number { get; set; }
        public int? RFB_Cargo_Type { get; set; }
        public int? RFB_Country_Of_Origin { get; set; }
        public int? RFB_Delivery_Solution { get; set; }
        public string RFB_Pay_Solution { get; set; }
        public int? RFB_Status { get; set; }
        public float? RFB_Total_Price { get; set; }
        public DateTime? RFB_Signature_Date { get; set; }
        public int? RFB_Country_Id_Fk { get; set; }



    }




    public class Party_MarketingInterface_ViewModel
    {
        [Key]
        public int Prt_Id { get; set; }
        public string Prt_Last_Name { get; set; }
        public string Prt_Creator_User_Id_Fk { get; set; }
        public string Prt_Creator_User_FullName { get; set; }
        public DateTime Prt_Create_Date { get; set; }
    }

    public class TM_Customer_Supervisor_Status_Result_ViewModel
    {
        [Key]
        public int SSR_Id { get; set; }
        public DateTime SSR_Create_Date { get; set; }
        public string SSR_User_Id_Fk { get; set; }
        public int SSR_First_Status { get; set; }
        public int SSR_Second_Status { get; set; }
        public string SSR_Desc { get; set; }
        public int SSR_Last_Record { get; set; }
        public int SSR_Customer_Code_Fk { get; set; }
        public int SSR_Supervisor_Broker_Type { get; set; }

    }
    public class Excell_Clue_Follow
    {
        [Key]
        public int Prt_Id { get; set; }
        public string Prt_Show_Name { get; set; }
        public string Prt_Main_Tel { get; set; }
        public DateTime Prt_Create_Date { get; set; }
        public string Prt_User_FullName { get; set; }
        public DateTime CFU_Date { get; set; }
        public string CFU_Follower_UserName { get; set; }
        public string CAA_Area_Name { get; set; }
        public string UserName { get; set; }
        public int CFU_Status { get; set; }
    }
    public class Excell_Clue_Merge
    {
        [Key]
        public int Ah_Id { get; set; }
        public DateTime Ah_CreateDate { get; set; }
        public string User_FullName { get; set; }
        public int Prt_Id { get; set; }
        public string Prt_Show_Name { get; set; }
        public string Prt_Main_Tel { get; set; }
        public string MergedIds { get; set; }
    }

    public class Customer_Validation_ViewHistory
    {
        [Key]
        public DateTime? view_Date { get; set; }
        public string view_Body { get; set; }
        public string view_Fullname { get; set; }
    }
    //public class Dashboard_Customer_ViewModel
    //{
    //    [Key]
    //    public long PartyID { get; set; }
    //    public string FirstName { get; set; }
    //    public string LastName { get; set; }
    //    public string FullName { get; set; }
    //    public string NationalID { get; set; }
    //    public string Mobile { get; set; }
    //    public string EconomicCode { get; set; }
    //    public string CompanyName { get; set; }
    //    public string CustomerNumber { get; set; }
    //    public string SecondCode { get; set; }
    //    public string CustomerType { get; set; }
    //    public string PCM_Discription { get; set; }
    //    public string IndustryName { get; set; }
    //    public string SubIndustryName { get; set; }
    //    public int? PCM_Status1 { get; set; }
    //    public int? PCM_Status2 { get; set; }
    //    public int? PCM_Status3 { get; set; }
    //    public string status1 { get; set; }
    //    public string status2 { get; set; }
    //    public string status3 { get; set; }
    //    public string status4 { get; set; }
    //    public decimal? Cv_Credit_Amount { get; set; }
    //    public string CVS_Title { get; set; }
    //    public decimal? list1400 { get; set; }
    //    public decimal? list1401 { get; set; }
    //    public decimal? list1402 { get; set; }
    //    public decimal? list1403 { get; set; }
    //    public decimal? list1404 { get; set; }
    //    public decimal? list1405 { get; set; }
    //    public int hasbirthday { get; set; }
    //    public decimal? Totalmandeh { get; set; }
    //    public string Seller_Code { get; set; }
    //    public long CustomerID { get; set; }
    //    public int? SSR_First_Status_1 { get; set; }
    //    public DateTime? SSR_Create_Date_1 { get; set; }
    //    public int? SSR_Second_Status_2 { get; set; }
    //    public DateTime? SSR_Create_Date_2 { get; set; }
    //    public int? SSR_First_Status_3 { get; set; }
    //    public DateTime? SSR_Create_Date_3 { get; set; }
    //    public string State_Name { get; set; }
    //}
    public class Dashboard_Customer_ViewModel
    {
        [Key]
        public long PartyID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName { get; set; }
        public string NationalID { get; set; }
        public string Mobile { get; set; }
        public string EconomicCode { get; set; }
        public string CompanyName { get; set; }
        public string CustomerNumber { get; set; }
        public string SecondCode { get; set; }
        public string CustomerType { get; set; }
        public string PCM_Discription { get; set; }
        public string IndustryName { get; set; }
        public string SubIndustryName { get; set; }
        public int? PCM_Status1 { get; set; }
        public int? PCM_Status2 { get; set; }
        public int? PCM_Status3 { get; set; }
        public string status1 { get; set; }
        public string status2 { get; set; }
        public string status3 { get; set; }
        public string status4 { get; set; }
        public decimal? Cv_Credit_Amount { get; set; }
        public string CVS_Title { get; set; }
        public decimal? list1400 { get; set; }
        public decimal? list1401 { get; set; }
        public decimal? list1402 { get; set; }
        public decimal? list1403 { get; set; }
        public decimal? list1404 { get; set; }
        public decimal? list1405 { get; set; }
        public int hasbirthday { get; set; }
        public decimal? Totalmandeh { get; set; }
        public string Seller_Code { get; set; }
        public long CustomerID { get; set; }
        public int? SSR_First_Status_1 { get; set; }
        public DateTime? SSR_Create_Date_1 { get; set; }
        public int? SSR_Second_Status_2 { get; set; }
        public DateTime? SSR_Create_Date_2 { get; set; }
        public int? SSR_First_Status_3 { get; set; }
        public DateTime? SSR_Create_Date_3 { get; set; }
        public string State_Name { get; set; }

        //گرید مشتری
        public string Customer_Grade { get; set; }
    }
    public class TM_Edications_Adviser_ViewModel
    {
        [Key]
        public int Prt_Id { get; set; }
        public int Prt_Gender { get; set; }
        public string Prt_First_Name { get; set; }
        public string Prt_Last_Name { get; set; }
        public string Prt_Person_NationalID { get; set; }
        public string Prt_IDNumber { get; set; }
        public string Prt_FatherName { get; set; }
        public string Prt_Mobile_Tel { get; set; }
        public string Prt_Main_Tel { get; set; }
        public DateTime? Prt_BirthDate { get; set; }
        public string Prt_BirthDate_Text { get; set; }
        public string Prt_Address { get; set; }
        public DateTime Prt_Create_Date { get; set; }
        public string Prt_Creator_User_Id_Fk { get; set; }
        public string Prt_User_FullName { get; set; }
        public int Prt_Country_Id_Fk { get; set; }
        public int Prt_State_Id_Fk { get; set; }
        public int Prt_City_Id_Fk { get; set; }
        public int Prt_Area_Id_Fk { get; set; }
        public string Prt_Country_Name { get; set; }
        public string Prt_State_Name { get; set; }
        public string Prt_City_Name { get; set; }
        public string Prt_Area_Name { get; set; }
        public string Prt_PostCode { get; set; }
        public string Schools { get; set; }
        public string Edications_Degree { get; set; }
        public string Prt_Education { get; set; }
    }
    public class TM_Educations_Advisers_Attachments_List_Query_ViewModel

    {
        public List<TM_Educations_Advisers_Attachments_Query> TM_Educations_Advisers_Attachments_List_Query_All { get; set; }

    }
    public class All_Calls_Excell

    {
        [Key]
        public int ACal_Id { get; set; }
        public DateTime ACal_Date { get; set; }
        public string ACal_User_Id_Fk { get; set; }
        public string ACal_Subject { get; set; }
        public int ACal_Status { get; set; }
        public int ACal_Type { get; set; }
        public DateTime? ACal_Do_Date { get; set; }
        public string ACal_Related_Table_Name { get; set; }
        public int? ACal_Form_Code { get; set; }
        public int? ACal_Related_Id_Fk { get; set; }
        public int? ACal_Duration { get; set; }
        public int ACal_Sms_Reminder { get; set; }
        public DateTime? ACal_Reminder_Time { get; set; }
        public string ACal_Desc { get; set; }
        public string Mov_User_First_Name { get; set; }
        public string Mov_User_Last_Name { get; set; }
        public string extra_details { get; set; }
        public string type { get; set; }
        public string CustomerNumber { get; set; }

    }
    public class All_Meetings_Excell

    {
        [Key]
        public int AMeet_Id { get; set; }
        public DateTime AMeet_Date { get; set; }
        public string AMeet_User_Id_Fk { get; set; }
        public string AMeet_Subject { get; set; }
        public int AMeet_Status { get; set; }
        public int AMeet_Type { get; set; }
        public DateTime? AMeet_Do_Date { get; set; }
        public string AMeet_Duration { get; set; }
        public string AMeet_Persons_In_Meeting_Ids { get; set; }
        public string AMeet_Persons_In_Meeting_Names { get; set; }
        public string AMeet_Location { get; set; }
        public DateTime? AMeet_Reminder_Time { get; set; }
        public string AMeet_Sms_Reminder { get; set; }
        public string AMeet_Desc { get; set; }
        public string AMeet_Related_Table_Name { get; set; }
        public int? AMeet_Realted_Id_Fk { get; set; }
        public int? AMeet_Form_Code { get; set; }
        public string Mov_User_First_Name { get; set; }
        public string Mov_User_Last_Name { get; set; }
        public string extra_details { get; set; }
        public string type { get; set; }
        public string CustomerNumber { get; set; }
    }
    public class Note_ViewModel
    {
        [Key]
        public int Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; }
    }
    public class ProfileViewModel
    {
        public List<object> Records { get; set; }
    }
    public class TM_All_Risk_Identification_ViewModel

    {
        [Key]
        public int Stkh_Id { get; set; }
        public DateTime Stkh_Create_Date { get; set; }
        public string Stkh_User_Id_Fk { get; set; }
        public int Stkh_Code { get; set; }
        public int Stkh_Type { get; set; }
        public string Stkh_Title { get; set; }
        public string Stkh_Desc { get; set; }
        public string Stkh_FullName { get; set; }
        public string Stkh_FullName2 { get; set; }
        public string Stkh_FullName3 { get; set; }
        public string Stkh_Department_Name { get; set; }
        public string Stkh_User_Id_Fk_opposite_side { get; set; }
        public string Stkh_Desc2 { get; set; }
        public string Stkh_User_Id_Fk_Follower_Name { get; set; }
        public bool Stkh_IsDeleted { get; set; }
        public string Stkh_Corrective_Actions { get; set; }
        public string Stkh_ProcessExpert_Description { get; set; }
        public string Stkh_Admin_Description { get; set; }
        public string Stkh_ProcessExpert { get; set; }
        public bool Stkh_Opposite_Side_Show { get; set; }
        public bool Stkh_ProcessExpert_Show { get; set; }
        public string Stkh_ProcessExpert_FullName { get; set; }
    }
    public class Excell_Clue_CallCenter
    {
        public string Prt_First_Name { get; set; }
        public string Prt_Last_Name { get; set; }
        public string Prt_Company_Name { get; set; }
        public string City_Name { get; set; }
        public string Prt_Main_Tel { get; set; }
        public string Act_Body { get; set; }
        public DateTime Prt_Create_Date { get; set; }
        public string Act_Result { get; set; }
        public string Prt_ListCampaign { get; set; }
        public string Prt_NameCampaign { get; set; }
        public string Prt_Creator_User { get; set; }
        public string Act_Worker { get; set; }
    }
    public class TM_Party_Main_Dashboard
    {
        [Key]
        public int Prt_Id { get; set; }
        public int Prt_P_C { get; set; }
        public int Prt_Gender { get; set; }
        public string Prt_First_Name { get; set; }
        public string Prt_Last_Name { get; set; }
        public string Prt_Company_Name { get; set; }
        public string Prt_Show_NationalID { get; set; }
        public string Prt_Main_Tel { get; set; }
        public int Prt_Last_Status { get; set; }
        public int Prt_Industry_Id_Fk { get; set; }
        public int Prt_Sub_Industry_Id_Fk { get; set; }
        public string Prt_Request_Product_Name { get; set; }
        public int Prt_State_Id_Fk { get; set; }
        public DateTime? Prt_Create_Date { get; set; }
        public string Foll_Result { get; set; }
        public int? Foll_Status { get; set; }
        public int? Prt_Call_In_Out { get; set; }
        public string Prt_Request_Part { get; set; }
        public string IndustryName { get; set; }
        public string Prt_ListCampaign { get; set; }
        public string State_Name { get; set; }
        public DateTime? CFU_Date { get; set; }
    }
    public class TM_Part_Grade_ViewModel
    {
        [Key]
        public int PG_ID { get; set; }
        public string PG_Title { get; set; }
        public long PG_Price { get; set; }
        public string PG_Creator_User_Id_Fk { get; set; }
        public string Part_Grade_User_FullName { get; set; }
        public DateTime PG_CreateDate { get; set; }

    }
    public class TM_Part_Material_ViewModel
    {
        [Key]
        public int PM_ID { get; set; }
        public string PM_Name { get; set; }
        public double PM_Density { get; set; }
        public string PM_Creator_User_Id_Fk { get; set; }
        public string Part_Material_User_FullName { get; set; }
        public DateTime PM_CreateDate { get; set; }

    }
    public class TM_Part_Shape_ViewModel
    {
        [Key]
        public int PS_ID { get; set; }
        public string PS_Title { get; set; }
        public bool PS_Type { get; set; }
        public int? PS_ParentId { get; set; }
        public string PS_Creator_User_Id_Fk { get; set; }
        public string Part_Shape_User_FullName { get; set; }
        public DateTime PS_CreateDate { get; set; }
        public string Parent_Part_Shape_Name { get; set; }
    }
    public class TM_State_Agent_ViewModel
    {
        [Key]
        public int SA_Id { get; set; }
        public int SA_State_Id_Fk { get; set; }
        public string SA_State_Name { get; set; }
        public string SA_Agent_Id_Fk { get; set; }
        public string SA_Agent_FullName { get; set; }
        public DateTime SA_CreateDate { get; set; }
        public string SA_Creator_User_Id_Fk { get; set; }
        public string SA_Creator_User_FullName { get; set; }
        public bool SA_IsActive { get; set; }
    }
    public class Dashboard_StateCustomer_ViewModel
    {
        [Key]
        public long PartyID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName { get; set; }
        public string NationalID { get; set; }
        public string Mobile { get; set; }
        public string EconomicCode { get; set; }
        public string CompanyName { get; set; }
        public string CustomerNumber { get; set; }
        public string SecondCode { get; set; }
        public string CustomerType { get; set; }
        public string PCM_Discription { get; set; }
        public string IndustryName { get; set; }
        public string SubIndustryName { get; set; }
        public int? PCM_Status1 { get; set; }
        public int? PCM_Status2 { get; set; }
        public int? PCM_Status3 { get; set; }
        public string status1 { get; set; }
        public string status2 { get; set; }
        public string status3 { get; set; }
        public string status4 { get; set; }
        public decimal? Cv_Credit_Amount { get; set; }
        public string CVS_Title { get; set; }
        public decimal? list1400 { get; set; }
        public decimal? list1401 { get; set; }
        public decimal? list1402 { get; set; }
        public decimal? list1403 { get; set; }
        public decimal? list1404 { get; set; }
        public int hasbirthday { get; set; }
        public decimal? Totalmandeh { get; set; }
        public long CustomerID { get; set; }
        public string State_Name { get; set; }
    }


    public class TM_AllSupliyer_ViewModel
    {
        [Key]
        public int IndustryID { get; set; }
        public string IndustryName { get; set; }
        public DateTime? Industry_CreateDate { get; set; }
        public string Industry_Creator_User_Id_Fk { get; set; }
        public string Industry_User_FullName { get; set; }
        public int? ParentIndustryID { get; set; }
        public string ParentIndustry_Name { get; set; }
    }

    public class TM_All_Comunicate_With_HR_ViewModel

    {
        [Key]
        public int Stkh_Id { get; set; }
        public DateTime Stkh_Create_Date { get; set; }
        public string Stkh_User_Id_Fk { get; set; }
        public int Stkh_Code { get; set; }
        public int Stkh_Type { get; set; }
        public string Stkh_Title { get; set; }
        public string Stkh_Desc { get; set; }
        public string Stkh_FullName { get; set; }
        public string Stkh_FullName2 { get; set; }
        public string Stkh_FullName3 { get; set; }
        public string Stkh_Department_Name { get; set; }
        public string Stkh_User_Id_Fk_opposite_side { get; set; }
        public string Stkh_Desc2 { get; set; }
        public string Stkh_User_Id_Fk_Follower_Name { get; set; }
        public int? Stkh_Type_Comunicate { get; set; }
        public string Stkh_Answer_Desc { get; set; }
        public string Stkh_Management_Note { get; set; }
        public Boolean Stkh_Security { get; set; }
        public bool Stkh_IsDeleted { get; set; }
    }

    public class TM_Buy_Product_Group_Expert_ViewModel
    {
        [Key]
        public int CSE_Id { get; set; }
        public DateTime CSE_Create_Date { get; set; }
        public string CSE_User_Id_Fk { get; set; }
        public string CSE_Supervisor_User_Id_Fk { get; set; }
        public string CSE_Expert_User_Id_Fk { get; set; }
        public int CSE_Last_Record { get; set; }
        public string CSE_Supervisor_FullName { get; set; }
        public string CSE_Expert_FullName { get; set; }
        public string CSE_Creator_FullName { get; set; }
        public string CSE_Expert_Names { get; set; }
    }
    public class TM_Educations_Course_Request_ViewModel
    {
        [Key]
        public int ECR_Id { get; set; }
        public string ECR_Course_Name { get; set; }
        public int ECR_Status { get; set; }
        public string ECR_User_Id_Fk { get; set; }
        public string User_FullName { get; set; }
        public DateTime ECR_CreateDate { get; set; }
        public bool ECR_IsDeleted { get; set; }
        public string ECR_Description { get; set; }
        public string ECR_Admin_Id_Fk { get; set; }
        public string Admin_User_FullName { get; set; }
        public string ECR_Unit { get; set; }
        public string ECR_Duration { get; set; }
        public DateTime? ECR_Required_Date { get; set; }
        public string ECR_Required_Date_Text { get; set; }
        public string ECR_Teacher { get; set; }
        public int ECR_Location { get; set; }
        public int ECR_Type { get; set; }
        public string ECR_Goals { get; set; }
        public string ECR_Syllabus { get; set; }
        public string ECR_Learners { get; set; }
    }

    public class TM_All_Risk_Identification_Attachments_List_Query_ViewModel

    {
        public List<TM_All_Risk_Identification_Attachments_Query> TM_All_Risk_Identification_Attachments_List_Query_All { get; set; }

    }

    //public class TM_AllIndustry_ViewModel2
    //{
    //    [Key]
    //    public int IndustryID { get; set; }
    //    public string IndustryName { get; set; }
    //    public DateTime? Industry_CreateDate { get; set; }
    //    public string Industry_Creator_User_Id_Fk { get; set; }
    //    public string Industry_User_FullName { get; set; }
    //    public int? ParentIndustryID { get; set; }
    //    public string ParentIndustry_Name { get; set; }
    //    public int? ClueCount { get; set; }
    //    public int? CustomerCount { get; set; }
    //}
    public class TM_All_Accounting_Property_ViewModel

    {
        [Key]
        public int Stkh_Id { get; set; }
        public DateTime Stkh_Create_Date { get; set; }
        public string Stkh_User_Id_Fk { get; set; }
        public string Stkh_Code { get; set; }
        public int Stkh_Type { get; set; }
        public string Stkh_Title { get; set; }
        public string Stkh_Desc { get; set; }
        public string Stkh_FullName { get; set; }
        public string Stkh_FullName2 { get; set; }
        public string Stkh_FullName3 { get; set; }
        public string Stkh_Department_Name { get; set; }
        public string Stkh_User_Id_Fk_opposite_side { get; set; }
        public string Stkh_Desc2 { get; set; }
        public string Stkh_Desc3 { get; set; }
        public string Stkh_User_Id_Fk_Follower_Name { get; set; }
    }
    public class TM_Talented_Personnel_ViewModel
    {
        [Key]
        public int TP_Id { get; set; }
        public long TP_Personel_Id_Fk { get; set; }
        public string TP_Personel_FullName { get; set; }
        public string TP_Current_Unit { get; set; }
        public string TP_Future_Unit { get; set; }
        public string TP_Current_Skill { get; set; }
        public string TP_Future_Skill { get; set; }
        public string TP_Characteristic { get; set; }
        public string TP_Suggested_Post { get; set; }
        public string TP_Description { get; set; }
        public string TP_Creator_User_Id_Fk { get; set; }
        public string TP_Creator_User_Fullname { get; set; }
        public DateTime TP_CreateDate { get; set; }
        public bool TP_IsDeleted { get; set; }
    }
    public class TM_Suggestions_ViewModel_pagging
    {
        public List<TM_Suggestions_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    public class TM_Customer_Refund_Request_ViewModel
    {
        [Key]
        public int CRR_Id { get; set; }
        public long CRR_Customer_Id { get; set; }
        public string CRR_Customer_FullName { get; set; }
        public string CRR_Desc { get; set; }
        public int CRR_Status { get; set; }
        public decimal CRR_Price { get; set; }
        public DateTime? CRR_Payment_Date { get; set; }
        public string CRR_Payment_Date_Text { get; set; }
        public string CRR_User_Id_Fk { get; set; }
        public string CRR_User_FullName { get; set; }
        public DateTime CRR_Create_Date { get; set; }
        public bool CRR_IsDeleted { get; set; }
    }
    public class TM_Customer_Refund_Request_ViewModel2

    {
        public List<TM_Customer_Refund_Request_ViewModel> TM_Customer_Refund_Request_ViewModel { get; set; }

    }
    public class TM_Request_Compensation_Customer_ViewModel
    {
        [Key]
        public int RCC_Id { get; set; }
        public long RCC_Customer_Id { get; set; }
        public string RCC_Customer_FullName { get; set; }
        public string RCC_Desc { get; set; }
        public int RCC_Status { get; set; }
        public decimal RCC_Price { get; set; }
        public DateTime? RCC_Payment_Date { get; set; }
        public string RCC_Payment_Date_Text { get; set; }
        public string RCC_User_Id_Fk { get; set; }
        public string RCC_User_FullName { get; set; }
        public DateTime RCC_Create_Date { get; set; }
        public bool RCC_IsDeleted { get; set; }
        public string RCC_Factor_No { get; set; }
    }
    public class TM_Request_Compensation_Customer_ViewModel2

    {
        public List<TM_Request_Compensation_Customer_ViewModel> TM_Request_Compensation_Customer_ViewModel { get; set; }

    }

    public class TM_Request_From_IT_Department_ViewModel
    {
        [Key]
        public int Sug_Id { get; set; }
        public DateTime? Sug_Create_Date { get; set; }
        public string Sug_User_Id_Fk { get; set; }
        public int Sug_dep_Id_Fk { get; set; }
        public string Sug_Subject { get; set; }
        public string Sug_Body { get; set; }
        public string Sug_Type_Id { get; set; }
        public string Sug_Type_Text { get; set; }
        public int Sug_For_Dep_Id { get; set; }
        public string User_Full_Name { get; set; }
        public string Creator_Full_Name { get; set; }


        public string Sug_Create_Date_Text { get; set; }
        public int Sug_No { get; set; }
        public int Sug_Status { get; set; }
        public string Sug_Creator_User_Id_Fk { get; set; }
        public string Sug_Creator_User_Text_Fk { get; set; }
        public string Sug_Status_Reason { get; set; }
        public int? Act_Status_His { get; set; }
        public string ActHis_Result { get; set; }
        public string Act_User_Worker_History_Full_Name { get; set; }
        public string ActHis_Worker_User_Id_Fk { get; set; }

        public long? Sug_Reward { get; set; }
        public int Sug_Sussestion_Criticism_Type { get; set; }
        public string Sug_Department { get; set; }
        public int? Sug_Deleted { get; set; }
        public DateTime? Sug_Answer_Date { get; set; }


        public List<All_Forms_Status_ViewModel> All_Forms_Status_ViewModel { get; set; } 
        
    }

    public class TM_Request_From_IT_Department_Attachments_List_Query_ViewModel

    {
        public List<TM_Request_From_IT_Department_Attachments_Query> TM_Request_From_IT_Department_Attachments_Query_All { get; set; }

    }
    //public class TM_Request_From_IT_Department_Attachments_List_Query_ViewModel

    //{
    //    public List<TM_Request_From_IT_Department_Attachments_Query> TM_Request_From_IT_Department_Attachments_Query_All { get; set; }

    //}
    public class TM_FRM_Roles_ViewModel
    {
        [Key]
        public int RoleID { get; set; }
        public string RoleName { get; set; }
        public int Role_Value { get; set; }
        public DateTime Role_Create_Date { get; set; }
        public string Role_User_Id_Fk { get; set; }
        public string Role_User_FullName { get; set; }
    }

    public class TM_FRM_UserRoles_ViewModel
    {
        [Key]
        public int UserRoleID { get; set; }
        public string UserID_FK { get; set; }
        public int RoleID_FK { get; set; }
        public int FormID_FK { get; set; }
        public string Form_Name { get; set; }
        public string Form_User_Name_FullName { get; set; }
        public string Form_Policy_Name { get; set; }
        public DateTime Role_Create_Date { get; set; }
        public string Role_Create_User_Id { get; set; }
        public string Creator_User_FullName { get; set; }


    }

    public class TM_Request_Employee_Test_ViewModel
    {
        [Key]
        public int RET_Id { get; set; }
        public long RET_Employee_Id_Fk { get; set; }
        public string RET_Employee_FullName { get; set; }
        public int RET_Test_Id_Fk { get; set; }
        public string RET_Test_Name { get; set; }
        public string RET_User_Id_Fk { get; set; }
        public string RET_User_Fullname { get; set; }
        public DateTime RET_CreateDate { get; set; }
        public DateTime? RET_Done_Date { get; set; }
        public string RET_Done_Date_Text { get; set; }
        public int RET_Status { get; set; }
        public bool RET_IsDeleted { get; set; }
        public int RET_PartyType { get; set; }
        public string RET_Test_URL { get; set; }
    }
    public class TM_Request_Employee_Test_ViewModel2
    {
        [Key]
        public int RET_Id { get; set; }
        public long RET_Employee_Id_Fk { get; set; }
        public string RET_Employee_FullName { get; set; }
        public int RET_Test_Id_Fk { get; set; }
        public string RET_Test_Name { get; set; }
        public string RET_Test_URL { get; set; }
        public string RET_User_Id_Fk { get; set; }
        public string RET_User_Fullname { get; set; }
        public DateTime RET_CreateDate { get; set; }
        public DateTime? RET_Done_Date { get; set; }
        public int RET_Status { get; set; }
        public bool RET_IsDeleted { get; set; }
        public int RET_PartyType { get; set; }
        public string Test_Result { get; set; }
    }
    public class TM_AllProcess_ViewModel
    {
        [Key]
        public int ProcessID { get; set; }
        public string ProcessName { get; set; }
        public DateTime? Process_CreateDate { get; set; }
        public string Process_Creator_User_Id_Fk { get; set; }
        public string Process_User_FullName { get; set; }
        public int? MainProcessID { get; set; }
        public string MainProcess_Name { get; set; }
        public int? SubProcessID { get; set; }
        public string SubProcess_Name { get; set; }
        public int? DetailProcessID { get; set; }
        public string DetailProcess_Name { get; set; } 
        //public string Process_Code { get; set; }
        //public string Process_Type { get; set; } //Type in: "Group","Process","SubProcess","Action" 
        //public string Process_Desc { get; set; }
        //public bool IsActive { get; set; }
    }

    public class TM_AllHistory_ViewModel
    {
        public DateTime Ah_CreateDate { get; set; }
        public string CreatorFullName { get; set; } //  نام فارسی کاربر
        public string Ah_Comment { get; set; }
    }
    public class TM_FRM_Role_Form_Filed_Value_OwnershipViewModel
    {
        [Key]
        public int ROS_Id { get; set; }
        public int ROS_Form_Field_Value_ID_FK { get; set; }
        public int ROS_Form_Field_ID_FK { get; set; }
        public string ROS_Field_Idies_For_Select_Fk { get; set; }
        public string ROS_Field_Idies_For_Select_Text { get; set; }
        public int ROS_Role_Owner_Id_Fk { get; set; }
        public string ROS_Role_Owner_Text { get; set; }
        public DateTime ROS_Create_Date { get; set; }
        public int ROS_Form_ID_FK { get; set; }
        public string ROS_User_Id_Fk { get; set; }
    }
    public class TM_Customer_Validation_Attachments_Query2

    {
        [Key]
        public int Att_Id { get; set; }
        public string Att_File_Name { get; set; }
        public string Att_File_Type { get; set; }
        public string Att_File_Link { get; set; }
        public string Att_Description { get; set; }
        public DateTime Att_Date { get; set; }
        public string Att_User_Id_Fk { get; set; }
        public string Att_Date_Text { get; set; }
        public string Att_Time_Text { get; set; }
        public int Att_Master_Id_Fk { get; set; }
        public string User_Full_Name { get; set; }
        public bool IsDeleted { get; set; }
    }
    public class TM_All_Calls_ViewModel2

    {
        [Key]
        public int ACal_Id { get; set; }
        public DateTime ACal_Date { get; set; }
        public string ACal_Date_Text { get; set; }
        public string ACal_User_Id_Fk { get; set; }
        public string ACal_Subject { get; set; }
        public int ACal_Status { get; set; }
        public int ACal_Type { get; set; }
        public DateTime? ACal_Do_Date { get; set; }
        public string ACal_Do_Date_Text { get; set; }
        public string ACal_Related_Table_Name { get; set; }
        public int? ACal_Form_Code { get; set; }
        public int? ACal_Related_Id_Fk { get; set; }
        public int? ACal_Duration { get; set; }
        public int ACal_Sms_Reminder { get; set; }
        public DateTime? ACal_Reminder_Time { get; set; }
        public string ACal_Reminder_Time_Text { get; set; }
        public string ACal_Desc { get; set; }
        public string Mov_User_First_Name { get; set; }
        public string Mov_User_Last_Name { get; set; }

    }
    public class TM_All_Meetings_ViewModel2

    {
        [Key]
        public int AMeet_Id { get; set; }
        public DateTime AMeet_Date { get; set; }
        public string AMeet_Date_Text { get; set; }
        public string AMeet_User_Id_Fk { get; set; }
        public string AMeet_Subject { get; set; }
        public int AMeet_Status { get; set; }
        public int AMeet_Type { get; set; }
        public DateTime? AMeet_Do_Date { get; set; }
        public string AMeet_Do_Date_Text { get; set; }
        public string AMeet_Duration { get; set; }
        public string AMeet_Persons_In_Meeting_Ids { get; set; }
        public string AMeet_Persons_In_Meeting_Names { get; set; }
        public string AMeet_Location { get; set; }
        public DateTime? AMeet_Reminder_Time { get; set; }
        public string AMeet_Reminder_Time_Text { get; set; }
        public string AMeet_Sms_Reminder { get; set; }
        public string AMeet_Desc { get; set; }
        public string AMeet_Related_Table_Name { get; set; }
        public int? AMeet_Realted_Id_Fk { get; set; }
        public int? AMeet_Form_Code { get; set; }
        public string Mov_User_First_Name { get; set; }
        public string Mov_User_Last_Name { get; set; }

    }
    public class TM_Notes_ViewModel2
    {
        [Key]
        public int TN_ID { get; set; }
        public int TN_Customer_Type { get; set; }
        public string TN_Customer_Code { get; set; }
        public string TN_Customer_FullName { get; set; }
        public string TN_Subject { get; set; }
        public string TN_Description { get; set; }
        public DateTime TN_Create_Date { get; set; }
        public string TN_Create_Date_Text { get; set; }
        public string TN_Creator_User { get; set; }
        public string TN_Creator_User_FullName { get; set; }
        public bool TN_IsDeleted { get; set; }
    }

    public class All_Forms_Status_ViewModel 
    {
        [Key]
        public int Status_Value { get; set; }  
        public string Status_Name { get; set; }
        public string Status_Color { get; set; } 

    }
    public class TM_PartSetting_Shape_ViewModel
    {
        [Key]
        public int PSS_ID { get; set; }
        public string PSS_Code { get; set; }
        public DateTime PSS_CreateDate { get; set; }
        public string PSS_Title { get; set; }
        public string PSS_Dimentions { get; set; }
        public string PSS_Creator_User_Id_Fk { get; set; }
        public string PSS_Creator_User_FullName { get; set; }
        public bool PSS_IsDeleted { get; set; }
    }
    public class TM_PartSetting_Material_ViewModel
    {
        [Key]
        public int PSM_ID { get; set; }
        public string PSM_Code { get; set; }
        public DateTime PSM_CreateDate { get; set; }
        public string PSM_Title { get; set; }
        public decimal PSM_Density { get; set; }
        public string PSM_Creator_User_Id_Fk { get; set; }
        public string PSM_Creator_User_FullName { get; set; }
        public bool PSM_IsDeleted { get; set; }
    }
    public class TM_PartSetting_Grade_ViewModel
    {
        [Key]
        public int PSG_ID { get; set; }
        public string PSG_Code { get; set; }
        public DateTime PSG_CreateDate { get; set; }
        public string PSG_Title { get; set; }
        public string PSG_Creator_User_Id_Fk { get; set; }
        public string PSG_Creator_User_FullName { get; set; }
        public bool PSG_IsDeleted { get; set; }
    }
    public class TM_PartSetting_Steel_ViewModel
    {
        [Key]
        public int PSST_ID { get; set; }
        public string PSST_Code { get; set; }
        public DateTime PSST_CreateDate { get; set; }
        public string PSST_Title { get; set; }
        public string PSST_Creator_User_Id_Fk { get; set; }
        public string PSST_Creator_User_FullName { get; set; }
        public bool PSST_IsDeleted { get; set; }
    }
    public class TM_PartSetting_Surface_ViewModel
    {
        [Key]
        public int PSSU_ID { get; set; }
        public string PSSU_Code { get; set; }
        public DateTime PSSU_CreateDate { get; set; }
        public string PSSU_Title { get; set; }
        public string PSSU_Creator_User_Id_Fk { get; set; }
        public string PSSU_Creator_User_FullName { get; set; }
        public bool PSSU_IsDeleted { get; set; }
    }
    public class TM_PartSetting_Maker_ViewModel
    {
        [Key]
        public int PSM_ID { get; set; }
        public string PSM_Code { get; set; }
        public DateTime PSM_CreateDate { get; set; }
        public string PSM_Title { get; set; }
        public string PSM_Creator_User_Id_Fk { get; set; }
        public string PSM_Creator_User_FullName { get; set; }
        public bool PSM_IsDeleted { get; set; }
        public int PSM_CountryId { get; set; }
        public int PSM_FactoryId { get; set; }
        public string PSM_CountryName { get; set; }
        public string PSM_FactoryName { get; set; }
    }
    public class TM_PartSetting_Size_ViewModel
    {
        [Key]
        public int PSSI_ID { get; set; }
        public string PSSI_Code { get; set; }
        public DateTime PSSI_CreateDate { get; set; }
        public string PSSI_Title { get; set; }
        public string PSSI_Creator_User_Id_Fk { get; set; }
        public string PSSI_Creator_User_FullName { get; set; }
        public bool PSSI_IsDeleted { get; set; }
        public string PSSI_Dimention1 { get; set; }
        public string PSSI_Dimention2 { get; set; }
        public string PSSI_Dimention3 { get; set; }
        public string PSSI_Dimention4 { get; set; }
        public string PSSI_Dimention5 { get; set; }
        public int PSSI_Shape_Id_Fk { get; set; }
        public string PSSI_Shape_Title { get; set; }
    }


    public class TM_Process_Actions_ViewModel 
    {
        [Key]
        public int TPA_ActionID { get; set; }
        public string TPA_User_Id_Fk { get; set; }
        public DateTime? TPA_Create_Date { get; set; }
        public string TPA_ActionCode { get; set; }
        public string TPA_ActionName { get; set; }
        public string TPA_Description { get; set; }
        public Boolean TPA_IsActive { get; set; }
        public int TPA_SortOrder { get; set; }
        public int TPA_Form_Id_Fk { get; set; }
        public string Calc_Form_Name { get; set; }

        public int TPA_Start_Status_Id_Fk { get; set; }
        public string TPA_Start_Status_Name { get; set; }

        public int TPA_End_Status_Id_Fk { get; set; } 
        public string TPA_End_Status_Name { get; set; }  

        public string Process_User_FullName { get; set; }
        public int? MainProcessID { get; set; }
        public string MainProcess_Name { get; set; }
        public int? SubProcessID { get; set; }
        public string SubProcess_Name { get; set; }
        public int? DetailProcessID { get; set; }
        public string DetailProcess_Name { get; set; }
        public string MicroProcess_Name { get; set; }
        



    }


    public class TM_Process_Actions_Parsial_ViewModel 
    {
        [Key]
        public int TPA_ActionID { get; set; }
        public string TPA_User_Id_Fk { get; set; }
        public DateTime? TPA_Create_Date { get; set; }
        public string TPA_ActionCode { get; set; }
        public string TPA_ActionName { get; set; }
        public string TPA_Description { get; set; }
        public Boolean TPA_IsActive { get; set; }
        public int TPA_SortOrder { get; set; }

        public string Process_User_FullName { get; set; }
        public int? MainProcessID { get; set; }
        public string MainProcess_Name { get; set; }
        public int? SubProcessID { get; set; }
        public string SubProcess_Name { get; set; }
        public int? DetailProcessID { get; set; }
        public string DetailProcess_Name { get; set; }
        public string MicroProcess_Name { get; set; }
        public string Conditon_Farsi { get; set; }

        public int TPA_Process_Id_Fk { get; set; }

        public string ParentNodes { get; set; } 
        
    }

    public class TM_Process_Status_Transitoin_ViewModel 
    {
        [Key]
        public int LinkId { get; set; }
        public int StartStatusId { get; set; }
        public int StartStatus_Value { get; set; } 
        public string StartStatusName { get; set; }
        public int EndStatusId { get; set; }
        public int EndStatus_Value { get; set; } 
        public string EndStatusName { get; set; }
        public string ActionName { get; set; }  
        public int SourceFormId { get; set; }
        public string SourceFormName { get; set; }
        public int DestFormId { get; set; }
        public string DestFormName { get; set; } 
        public int ProcessId { get; set; }
        public string ProcessName { get; set; }
        public Boolean IsSystemTransition { get; set; }  
        public string Creator_User_Id_Fk { get; set; }
        public DateTime Create_Date { get; set; }
        public string Creator_FullName { get; set; }
        //public string All_Roles_Names { get; set; }
        public string Owner_User_FullName { get; set; }
        public string Owner_User_Id_Fk { get; set; } 
    }
    public class Process_Paths_ViewModel
    {
        public string FullPath { get; set; } 

    }
    public class ReadAllKala
    {
        [Key]
        public long ProductId { get; set; }
        public string ProductCode { get; set; }
        public string ProductTitle { get; set; }
    }

    public class TM_PartSetting_Kala_ViewModel
    {
        [Key]
        public int? PSK_Id { get; set; }
        public long PSK_PartID { get; set; }
        public string PSK_OldCode { get; set; }
        public string PSK_OldName { get; set; }
        public string PSK_Shape_FK_Id { get; set; }
        public string PSK_Size_FK_Id { get; set; }
        public string PSK_Surface_FK_Id { get; set; }
        public string PSK_Maker_FK_Id { get; set; }
        public string PSK_Material_FK_Id { get; set; }
        public string PSK_Grade_Steel_FK_Id { get; set; }
        public string PSK_NewCode { get; set; }
        public string PSK_NewName { get; set; }
        public DateTime? PSK_CreateDate { get; set; }
        public string PSK_CreatorUserId { get; set; }
        public string PSK_CreatorUserFullName { get; set; }
        public string PSK_WebName { get; set; }
        public long? PSK_WebID { get; set; }
    }

    public class TM_ProReason_ViewModel2
    {
        [Key]
        public int ProReason_Id { get; set; }
        public string ProReason_Title { get; set; }
        public int? ProReason_Parent_ID { get; set; }
        public string ProReason_Response_Time { get; set; }
        public string ProReason_Risk { get; set; }
        public string ProReason_Reproducibility { get; set; }
        public DateTime? ProReason_CreateDate { get; set; }
        public string ProReason_Creator_User_Id_Fk { get; set; }
        public string ProReason_User_FullName { get; set; }
        public string ParentProReason_Name { get; set; }
        public int? ProtestCount { get; set; }
        public int? ProReason_Owner { get; set; }
        public string ProReason_Owner_FullName { get; set; }
        public bool? ProReason_Is_Transfer_Number_Required { get; set; }
        public bool? ProReason_IsDeleted { get; set; }
    }

    public class TM_All_Behavioral_Feedback_ViewModel 

    {
        [Key]
        public int Stkh_Id { get; set; }
        public DateTime Stkh_Create_Date { get; set; }
        public string Stkh_User_Id_Fk { get; set; }
        public int Stkh_Code { get; set; }
        public int Stkh_Type { get; set; }
        public string Stkh_Title { get; set; }
        public string Stkh_Desc { get; set; }
        public string Stkh_FullName { get; set; }
        public string Stkh_FullName2 { get; set; }
        public string Stkh_FullName3 { get; set; }
        public string Stkh_Department_Name { get; set; }
        public string Stkh_User_Id_Fk_opposite_side { get; set; }
        public string Stkh_Desc2 { get; set; }
        public string Stkh_User_Id_Fk_Follower_Name { get; set; }
        public int? Stkh_Type_Comunicate { get; set; }
        public string Stkh_Answer_Desc { get; set; }
        public string Stkh_Management_Note { get; set; }
        public int Stkh_OK_NotOK_Staus { get; set; }
        public int Stkh_Show_In_Dashboard { get; set; }
    }

    public class TM_All_Comunicate_With_HSE_ViewModel 

    {
        [Key]
        public int Stkh_Id { get; set; }
        public DateTime Stkh_Create_Date { get; set; }
        public string Stkh_User_Id_Fk { get; set; }
        public int Stkh_Code { get; set; }
        public int Stkh_Type { get; set; }
        public string Stkh_Title { get; set; }
        public string Stkh_Desc { get; set; }
        public string Stkh_FullName { get; set; }
        public string Stkh_FullName2 { get; set; }
        public string Stkh_FullName3 { get; set; }
        public string Stkh_Department_Name { get; set; }
        public string Stkh_User_Id_Fk_opposite_side { get; set; }
        public string Stkh_Desc2 { get; set; }
        public string Stkh_User_Id_Fk_Follower_Name { get; set; }
        public int? Stkh_Type_Comunicate { get; set; }
        public string Stkh_Answer_Desc { get; set; }
        public string Stkh_Management_Note { get; set; }
    }
    public class TM_All_Comunicate_With_Internal_Department_ViewModel

    {
        [Key]
        public int Stkh_Id { get; set; }
        public DateTime Stkh_Create_Date { get; set; }
        public string Stkh_User_Id_Fk { get; set; }
        public int Stkh_Code { get; set; }
        public int Stkh_Type { get; set; }
        public string Stkh_Title { get; set; }
        public string Stkh_Desc { get; set; }
        public string Stkh_FullName { get; set; }
        public string Stkh_FullName2 { get; set; }
        public string Stkh_FullName3 { get; set; }
        public string Stkh_Department_Name { get; set; }
        public string Stkh_User_Id_Fk_opposite_side { get; set; }
        public string Stkh_Desc2 { get; set; }
        public string Stkh_User_Id_Fk_Follower_Name { get; set; }
        public int? Stkh_Type_Comunicate { get; set; }
        public string Stkh_Answer_Desc { get; set; }
        public string Stkh_Management_Note { get; set; }
    }
    public class TM_All_Comunicate_With_Laboratory_ViewModel

    {
        [Key]
        public int Stkh_Id { get; set; }
        public DateTime Stkh_Create_Date { get; set; }
        public string Stkh_User_Id_Fk { get; set; }
        public int Stkh_Code { get; set; }
        public int Stkh_Type { get; set; }
        public string Stkh_Title { get; set; }
        public string Stkh_Desc { get; set; }
        public string Stkh_FullName { get; set; }
        public string Stkh_FullName2 { get; set; }
        public string Stkh_FullName3 { get; set; }
        public string Stkh_Department_Name { get; set; }
        public string Stkh_User_Id_Fk_opposite_side { get; set; }
        public string Stkh_Desc2 { get; set; }
        public string Stkh_User_Id_Fk_Follower_Name { get; set; }
        public int? Stkh_Type_Comunicate { get; set; }
        public string Stkh_Answer_Desc { get; set; }
        public string Stkh_Management_Note { get; set; }
    }
    public class TM_All_Comunicate_With_Performance_Evaluation_ViewModel

    {
        [Key]
        public int Stkh_Id { get; set; }
        public DateTime Stkh_Create_Date { get; set; }
        public string Stkh_User_Id_Fk { get; set; }
        public int Stkh_Code { get; set; }
        public int Stkh_Type { get; set; }
        public string Stkh_Title { get; set; }
        public string Stkh_Desc { get; set; }
        public string Stkh_FullName { get; set; }
        public string Stkh_FullName2 { get; set; }
        public string Stkh_FullName3 { get; set; }
        public string Stkh_Department_Name { get; set; }
        public string Stkh_User_Id_Fk_opposite_side { get; set; }
        public string Stkh_Desc2 { get; set; }
        public string Stkh_User_Id_Fk_Follower_Name { get; set; }
        public int? Stkh_Type_Comunicate { get; set; }
        public string Stkh_Answer_Desc { get; set; }
        public string Stkh_Management_Note { get; set; }
    }

    public class TM_Process_Forms_ViewModel
    {
        [Key]
        public int Form_FormId { get; set; }
        public DateTime? Form_Create_Date { get; set; }
        public string Form_Create_User_Id_Fk { get; set; }
        public string Form_Name { get; set; }
        public string Form_Code { get; set; }
        public Boolean Form_IsActive { get; set; }
        public string Creator_Full_Name { get; set; }
        //public int Selected_Process_Id { get; set; }
        //public string Calc_Process_Name { get; set; } 
        
    }
    public class TM_Process_Process_ViewModel 
    {
        [Key]
        public int Processes_ProcessId { get; set; }
        public DateTime? Processes_Create_Date { get; set; }
        public string Processes_User_Id_Fk { get; set; }
        public string Processes_Name { get; set; }
        public string Processes_Code { get; set; }
        public Boolean Processes_IsActive { get; set; }
        public string Creator_Full_Name { get; set; } 


    }
    public class TM_All_Comunicate_With_Customer_ViewModel
    {
        [Key]
        public int ACWC_Id { get; set; }
        public int ACWC_ComunicateType { get; set; }
        public long ACWC_CustomerID { get; set; }
        public string ACWC_CustomerCode { get; set; }
        public string ACWC_CustomerFullName { get; set; }
        public string ACWC_Route { get; set; }
        public string ACWC_Broker { get; set; }
        public string ACWC_BrokerFullName { get; set; }
        public string ACWC_Subject { get; set; }
        public string ACWC_Discription { get; set; }
        public string ACWC_AI { get; set; }
        public string ACWC_Actions { get; set; }
        public bool ACWC_Broker_Show { get; set; }
        public string ACWC_Supervisor_Discription { get; set; }
        public string ACWC_Admin_Description { get; set; }
        public int ACWC_Status { get; set; }
        public DateTime ACWC_Create_Date { get; set; }
        public string ACWC_User_Id_Fk { get; set; }
        public string ACWC_User_FullName { get; set; }
        public bool ACWC_IsDeleted { get; set; }
        public string ACWC_AgentName { get; set; }
        public string ACWC_AgentPost { get; set; }
        public int? ACWC_CustomerType { get; set; }
        public int? ACWC_FormCode { get; set; }
        public string ACWC_FormName { get; set; }
        public long? ACWC_PartyId { get; set; }
        public int? ACWC_Tracking_Type { get; set; }
        public string ACWC_Tracking_Type_Name { get; set; }
    }


    public class TM_All_Comunicate_With_Customer_ViewModel2
    {
        [Key]
        public long CustomerID { get; set; }
        public string SecondCode { get; set; }
        public string FullName { get; set; }
        public string PE_UserID { get; set; }
        public long PartyId { get; set; }
    }

    public class TM_All_Comunicate_With_Customer_ViewModel3
    {
        public List<TM_All_Comunicate_With_Customer_ViewModel> TM_All_Comunicate_With_Customer_Query { get; set; }

    }
    public partial class TM_Request_Route_ViewModel
    {
        [Key]
        public int RR_ID { get; set; }
        public string RR_Customer_Name { get; set; }
        public string RR_Tel { get; set; }
        public string RR_National_ID { get; set; }
        public string RR_National_Code { get; set; }
        public string RR_Requester_Description { get; set; }
        public DateTime RR_Create_Date { get; set; }
        public string RR_User_Id_Fk { get; set; }
        public string RR_User_FullName { get; set; }
        public int RR_Status { get; set; }
        public bool RR_IsDeleted { get; set; }
    }
    public class FormulaCreateVm
    {
        public long ShapeId { get; set; }
        public string ShapeTitle { get; set; }
        public List<TM_PartSetting_ShapeParameters> Parameters { get; set; }
        public string PSSF_DisplayExpression { get; set; }
        public string PSSF_ExecExpressionJson { get; set; }
    }
    public partial class TM_PartSetting_ShapeParameters_ViewModel
    {
        [Key]
        public int PSSP_ID { get; set; }
        public int PSSP_ShapeId { get; set; }
        public string PSSP_Code { get; set; }
        public string PSSP_Title { get; set; }
    }
    public partial class TM_PartSetting_ShapeFormulas_ViewModel
    {
        [Key]
        public int PSSF_ID { get; set; }
        public int PSSF_ShapeId { get; set; }
        public string PSSF_DisplayExpression { get; set; }
        public string PSSF_ExecExpressionType { get; set; }
        public string PSSF_ExecExpressionJson { get; set; }
        public DateTime PSSF_CreateDate { get; set; }
        public string PSSF_Creator_User_Id_Fk { get; set; }
        public bool PSSF_IsLast { get; set; }
    }
    //public class Customer_Final_ViewModel
    //{
    //    [Key]
    //    public long PartyID { get; set; }
    //    public string FirstName { get; set; }
    //    public string LastName { get; set; }
    //    public string FullName { get; set; }
    //    public string NationalID { get; set; }
    //    public string Mobile { get; set; }
    //    public string EconomicCode { get; set; }
    //    public string CompanyName { get; set; }
    //    public string CustomerNumber { get; set; }
    //    public string SecondCode { get; set; }
    //    public string CustomerType { get; set; }
    //    public long CustomerID { get; set; }
    //    public string IndustryName { get; set; }
    //    public string State_Name { get; set; }
    //    public string SubIndustryName { get; set; }
    //    public decimal? Cv_Credit_Amount { get; set; }
    //    public string CVS_Title { get; set; }
    //    public int? PCM_Status1 { get; set; }
    //    public int? PCM_Status2 { get; set; }
    //    public int? PCM_Status3 { get; set; }
    //    public string status1 { get; set; }
    //    public string status2 { get; set; }
    //    public string status3 { get; set; }
    //    public string status4 { get; set; }
    //    public decimal? list1400 { get; set; }
    //    public decimal? list1401 { get; set; }
    //    public decimal? list1402 { get; set; }
    //    public decimal? list1403 { get; set; }
    //    public decimal? list1404 { get; set; }
    //    public decimal? list1405 { get; set; }
    //    public int hasbirthday { get; set; }
    //    public decimal? Totalmandeh { get; set; }
    //    public int? countofsr { get; set; }
    //    public int? countofq { get; set; }
    //    public int? countofo { get; set; }
    //    public int? countofi { get; set; }
    //    public int? countofri { get; set; }
    //    public int? countp { get; set; }
    //    public int? countop { get; set; }
    //    public int? CountQSamaneh { get; set; }
    //    public DateTime? MaxDate { get; set; }
    //}
    public class Customer_Final_ViewModel
    {
        [Key]
        public long PartyID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName { get; set; }
        public string NationalID { get; set; }
        public string Mobile { get; set; }
        public string EconomicCode { get; set; }
        public string CompanyName { get; set; }
        public string CustomerNumber { get; set; }
        public string SecondCode { get; set; }
        public string CustomerType { get; set; }
        public long CustomerID { get; set; }
        public string IndustryName { get; set; }
        public string State_Name { get; set; }
        public string SubIndustryName { get; set; }
        public decimal? Cv_Credit_Amount { get; set; }
        public string CVS_Title { get; set; }
        public int? PCM_Status1 { get; set; }
        public int? PCM_Status2 { get; set; }
        public int? PCM_Status3 { get; set; }
        public string status1 { get; set; }
        public string status2 { get; set; }
        public string status3 { get; set; }
        public string status4 { get; set; }
        public decimal? list1400 { get; set; }
        public decimal? list1401 { get; set; }
        public decimal? list1402 { get; set; }
        public decimal? list1403 { get; set; }
        public decimal? list1404 { get; set; }
        public decimal? list1405 { get; set; }
        public int hasbirthday { get; set; }
        public decimal? Totalmandeh { get; set; }
        public int? countofsr { get; set; }
        public int? countofq { get; set; }
        public int? countofo { get; set; }
        public int? countofi { get; set; }
        public int? countofri { get; set; }
        public int? countp { get; set; }
        public int? countop { get; set; }
        public int? CountQSamaneh { get; set; }
        public DateTime? MaxDate { get; set; }

        //گرید بندی مشتری
        public string CG_grade { get; set; } //گرید
        public decimal? CG_p_alive { get; set; } //احتمال خرید مجدد
        public string CG_loyalty_category { get; set; } //سطح وفاداری
        public decimal? CG_expected_revenue { get; set; } //درآمد مورد انتظار 6 ماهه
        public DateTime? CG_snapshot_date { get; set; } //تاریخ گزارش
    }
    public class Customer_isactive
    {
        [Key]
        public long CustomerID { get; set; }
        public int isactive { get; set; }
    }
    public class Customer_Final_ViewModel_pagging
    {
        public List<Customer_Final_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class Dashboard_GroupCustomer_ViewModel
    {
        [Key]
        public long PartyID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName { get; set; }
        public string NationalID { get; set; }
        public string Mobile { get; set; }
        public string EconomicCode { get; set; }
        public string CompanyName { get; set; }
        public string CustomerNumber { get; set; }
        public string SecondCode { get; set; }
        public string CustomerType { get; set; }
        public string PCM_Discription { get; set; }
        public string IndustryName { get; set; }
        public string SubIndustryName { get; set; }
        public int? PCM_Status1 { get; set; }
        public int? PCM_Status2 { get; set; }
        public int? PCM_Status3 { get; set; }
        public string status1 { get; set; }
        public string status2 { get; set; }
        public string status3 { get; set; }
        public string status4 { get; set; }
        public decimal? Cv_Credit_Amount { get; set; }
        public string CVS_Title { get; set; }
        public decimal? list1400 { get; set; }
        public decimal? list1401 { get; set; }
        public decimal? list1402 { get; set; }
        public decimal? list1403 { get; set; }
        public decimal? list1404 { get; set; }
        public decimal? list1405 { get; set; }
        public int hasbirthday { get; set; }
        public decimal? Totalmandeh { get; set; }
        public string Seller_Code { get; set; }
        public long CustomerID { get; set; }
        public string Seller_FullName { get; set; }
        public string State_Name { get; set; }
    }

    public class TM_Process_Statuses_ViewModel 
    {
        [Key]
        public int Status_StateId { get; set; }
        public DateTime Status_Create_Date { get; set; }
        public string Status_User_Id_Fk { get; set; }
        public int Status_FormId_Fk { get; set; }
        public string Status_Name { get; set; }
        public string Status_Code { get; set; }
        public Boolean Status_IsActive { get; set; }
        public string Creator_Full_Name { get; set; }
        public string Calc_Form_Name { get; set; }
        public int Selected_FormId_Fk { get; set; }    
        
    }
    public class TM_clue_ViewModel_final
    {
        [Key]
        public int Prt_Id { get; set; }
        public int Prt_P_C { get; set; }
        public int Prt_Type { get; set; }
        public int Prt_Gender { get; set; }
        public string Prt_First_Name { get; set; }
        public string Prt_Last_Name { get; set; }
        public string Prt_Company_Name { get; set; }
        public string Prt_Person_NationalID { get; set; }
        public string Prt_Company_NationalID { get; set; }
        public string Prt_Nationality { get; set; }
        public string Prt_Religion { get; set; }
        public string Prt_IDNumber { get; set; }
        public string Prt_IDSerial { get; set; }
        public string Prt_FatherName { get; set; }
        public int Prt_BirthPlace_Id_Fk { get; set; }
        public DateTime? Prt_BirthDate { get; set; }
        public DateTime? Prt_IssuanceDate { get; set; }
        public int Prt_IssuancePlace_Id_Fk { get; set; }
        public string Prt_LastModifier_User_Id_Fk { get; set; }
        public DateTime Prt_LastModificationDate { get; set; }
        public string Prt_Mobile_Tel { get; set; }
        public string Prt_Main_Tel { get; set; }
        public string Prt_Office_Tel { get; set; }
        public string Prt_Factory_Tel { get; set; }
        public string Prt_Internal_Tel { get; set; }
        public string Prt_Fax_Tel { get; set; }
        public string Prt_Email { get; set; }
        public string Prt_WebSite { get; set; }
        public int Prt_Post { get; set; }
        public string Prt_Post_Title { get; set; }
        public int Prt_Last_Status { get; set; }
        public int Prt_Industry_Id_Fk { get; set; }
        public int Prt_Sub_Industry_Id_Fk { get; set; }
        public string Prt_Request_Product_Name { get; set; }
        public string Prt_Request_Product_Type { get; set; }
        public int Prt_Country_Id_Fk { get; set; }
        public int Prt_State_Id_Fk { get; set; }
        public int Prt_City_Id_Fk { get; set; }
        public int Prt_Area_Id_Fk { get; set; }
        public string Prt_PostCode { get; set; }
        public string Prt_Address { get; set; }
        public string Prt_Description { get; set; }
        public string Prt_Creator_User_Id_Fk { get; set; }
        public long Prt_By_User_Id_Fk { get; set; }
        public DateTime? Prt_Create_Date { get; set; }
        public string persons { get; set; }
        public string Campains { get; set; }
        public string tels { get; set; }
        public int? Act_Status_His { get; set; }
        public string ActHis_Result { get; set; }
        public string Act_User_Worker_History_Full_Name { get; set; }
        public string ActHis_Worker_User_Id_Fk { get; set; }
        //public string Prt_Show_Name { get; set; }  
        public string Prt_User_First_Name { get; set; }
        public string Prt_User_Last_Name { get; set; }
        public string Branch_Name { get; set; }
        public string List_Tel { get; set; }
        public string Foll_Expert_Full_Name { get; set; }
        public string Foll_Result { get; set; }
        public int? Foll_Status { get; set; }
        public int? Foll_Area_Code { get; set; }
        public int? Foll_Area_Id { get; set; }
        public int? s1 { get; set; }
        public int? s2 { get; set; }
        public int? s3 { get; set; }
        public int? s4 { get; set; }
        public int? s5 { get; set; }
        public int? s6 { get; set; }
        public int? s7 { get; set; }
        public int? s8 { get; set; }
        public int? s9 { get; set; }
        public int? s10 { get; set; }
        public string e1 { get; set; }
        public string e2 { get; set; }
        public string e3 { get; set; }
        public string e4 { get; set; }
        public string e5 { get; set; }
        public string e6 { get; set; }
        public string e7 { get; set; }
        public string e8 { get; set; }
        public string e9 { get; set; }
        public string e10 { get; set; }
        public string PCA_Type_Title { get; set; }
        public string PCA_Reference_Title { get; set; }
        public int? Prt_Call_In_Out { get; set; }
        public DateTime? Move_Date { get; set; }
        public string Move_Customer_Code { get; set; }
        public long? Move_Prt_Id { get; set; }
        public string Move_User_Full_Name { get; set; }
        public string Move_User_Last_Name { get; set; }
        //public int? countofq { get; set; }
        //public int? countofi { get; set; }
        //public int? CountQSamaneh { get; set; }
        public string State_Name { get; set; }
        public string IndustryName { get; set; }
    }
    public class TM_Clue_ViewModel_final_pagging
    {
        public List<TM_clue_ViewModel_final> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    public class TM_Party_Main_ViewModel_Reg
    {
        [Key]
        public int Prt_Id { get; set; }
        public int Prt_P_C { get; set; }
        public int Prt_Type { get; set; }
        public int Prt_Gender { get; set; }
        public string Prt_First_Name { get; set; }
        public string Prt_Last_Name { get; set; }
        public string Prt_Company_Name { get; set; }
        public string Prt_Person_NationalID { get; set; }
        public string Prt_Company_NationalID { get; set; }
        public string Prt_Nationality { get; set; }
        public string Prt_Religion { get; set; }
        public string Prt_IDNumber { get; set; }
        public string Prt_IDSerial { get; set; }
        public string Prt_FatherName { get; set; }
        public int Prt_BirthPlace_Id_Fk { get; set; }
        public DateTime? Prt_BirthDate { get; set; }
        public DateTime? Prt_IssuanceDate { get; set; }
        public int Prt_IssuancePlace_Id_Fk { get; set; }
        public string Prt_LastModifier_User_Id_Fk { get; set; }
        public DateTime Prt_LastModificationDate { get; set; }
        public string Prt_Mobile_Tel { get; set; }
        public string Prt_Main_Tel { get; set; }
        public string Prt_Office_Tel { get; set; }
        public string Prt_Factory_Tel { get; set; }
        public string Prt_Internal_Tel { get; set; }
        public string Prt_Fax_Tel { get; set; }
        public string Prt_Email { get; set; }
        public string Prt_WebSite { get; set; }
        public int Prt_Post { get; set; }
        public string Prt_Post_Title { get; set; }
        public int Prt_Last_Status { get; set; }
        public int Prt_Industry_Id_Fk { get; set; }
        public int Prt_Sub_Industry_Id_Fk { get; set; }
        public string Prt_Request_Product_Name { get; set; }
        public string Prt_Request_Product_Type { get; set; }
        public int Prt_Country_Id_Fk { get; set; }
        public int Prt_State_Id_Fk { get; set; }
        public int Prt_City_Id_Fk { get; set; }
        public int Prt_Area_Id_Fk { get; set; }
        public string Prt_PostCode { get; set; }
        public string Prt_Address { get; set; }
        public string Prt_Description { get; set; }
        public string Prt_Creator_User_Id_Fk { get; set; }
        public long Prt_By_User_Id_Fk { get; set; }
        public DateTime? Prt_Create_Date { get; set; }
        public string persons { get; set; }
        public string Campains { get; set; }
        public string tels { get; set; }
        public string Address { get; set; }
        public int? Act_Status_His { get; set; }
        public string ActHis_Result { get; set; }
        public string Act_User_Worker_History_Full_Name { get; set; }
        public string ActHis_Worker_User_Id_Fk { get; set; }
        //public string Prt_Show_Name { get; set; }  
        public string Prt_User_First_Name { get; set; }
        public string Prt_User_Last_Name { get; set; }

        public string Branch_Name { get; set; }
        public string List_Tel { get; set; }
        public string Foll_Expert_Full_Name { get; set; }
        public string Foll_Result { get; set; }
        public int? Foll_Status { get; set; }
        public int? Foll_Area_Code { get; set; }
        public int? Foll_Area_Id { get; set; }
        public int? Prt_Call_In_Out { get; set; }
        public string Prt_Request_Part { get; set; }
        public int? countofq { get; set; }
        public int? countofi { get; set; }
        public int? CountQSamaneh { get; set; }
        public string State_Name { get; set; }
        public string IndustryName { get; set; }
        public string PCA_Type_Title { get; set; }
        public string PCA_Reference_Title { get; set; }
    }

    public class TM_All_Comunicate_With_Stock_Fath_ViewModel

    {
        [Key]
        public int Stkh_Id { get; set; }
        public DateTime Stkh_Create_Date { get; set; }
        public string Stkh_User_Id_Fk { get; set; }
        public int Stkh_Code { get; set; }
        public int Stkh_Type { get; set; }
        public string Stkh_Title { get; set; }
        public string Stkh_Desc { get; set; }
        public string Stkh_FullName { get; set; }
        public string Stkh_FullName2 { get; set; }
        public string Stkh_FullName3 { get; set; }
        public string Stkh_Department_Name { get; set; }
        public string Stkh_User_Id_Fk_opposite_side { get; set; }
        public string Stkh_Desc2 { get; set; }
        public string Stkh_User_Id_Fk_Follower_Name { get; set; }
        public int? Stkh_Type_Comunicate { get; set; }
        public string Stkh_Answer_Desc { get; set; }
        public string Stkh_Management_Note { get; set; }
        public Boolean Stkh_Security { get; set; }
    }
    public class TM_All_Comunicate_With_Stock_Khalij_ViewModel

    {
        [Key]
        public int Stkh_Id { get; set; }
        public DateTime Stkh_Create_Date { get; set; }
        public string Stkh_User_Id_Fk { get; set; }
        public int Stkh_Code { get; set; }
        public int Stkh_Type { get; set; }
        public string Stkh_Title { get; set; }
        public string Stkh_Desc { get; set; }
        public string Stkh_FullName { get; set; }
        public string Stkh_FullName2 { get; set; }
        public string Stkh_FullName3 { get; set; }
        public string Stkh_Department_Name { get; set; }
        public string Stkh_User_Id_Fk_opposite_side { get; set; }
        public string Stkh_Desc2 { get; set; }
        public string Stkh_User_Id_Fk_Follower_Name { get; set; }
        public int? Stkh_Type_Comunicate { get; set; }
        public string Stkh_Answer_Desc { get; set; }
        public string Stkh_Management_Note { get; set; }
        public Boolean Stkh_Security { get; set; }
    }
    public class TM_All_Comunicate_With_Stock_17Sh_ViewModel

    {
        [Key]
        public int Stkh_Id { get; set; }
        public DateTime Stkh_Create_Date { get; set; }
        public string Stkh_User_Id_Fk { get; set; }
        public int Stkh_Code { get; set; }
        public int Stkh_Type { get; set; }
        public string Stkh_Title { get; set; }
        public string Stkh_Desc { get; set; }
        public string Stkh_FullName { get; set; }
        public string Stkh_FullName2 { get; set; }
        public string Stkh_FullName3 { get; set; }
        public string Stkh_Department_Name { get; set; }
        public string Stkh_User_Id_Fk_opposite_side { get; set; }
        public string Stkh_Desc2 { get; set; }
        public string Stkh_User_Id_Fk_Follower_Name { get; set; }
        public int? Stkh_Type_Comunicate { get; set; }
        public string Stkh_Answer_Desc { get; set; }
        public string Stkh_Management_Note { get; set; }
        public Boolean Stkh_Security { get; set; }
    }
    public class SalesIndex_List_viewmodel
    {
        [Key]
        public long SalesPersonId { get; set; }
        public decimal? Farvardin { get; set; }
        public decimal? Ordibehesht { get; set; }
        public decimal? Khordad { get; set; }
        public decimal? Tir { get; set; }
        public decimal? Mordad { get; set; }
        public decimal? Shahrivar { get; set; }
        public decimal? Mehr { get; set; }
        public decimal? Aban { get; set; }
        public decimal? Azar { get; set; }
        public decimal? Dey { get; set; }
        public decimal? Bahman { get; set; }
        public decimal? Esfand { get; set; }
        public decimal? YearTotal { get; set; }
    }
    public class SalesIndex_List_viewmodel2
    {
        [Key]
        public long SalesPersonId { get; set; }
        public decimal? Farvardin { get; set; }
        public decimal? Ordibehesht { get; set; }
        public decimal? Khordad { get; set; }
        public decimal? Tir { get; set; }
        public decimal? Mordad { get; set; }
        public decimal? Shahrivar { get; set; }
        public decimal? Mehr { get; set; }
        public decimal? Aban { get; set; }
        public decimal? Azar { get; set; }
        public decimal? Dey { get; set; }
        public decimal? Bahman { get; set; }
        public decimal? Esfand { get; set; }
        public decimal? YearTotal { get; set; }
        public string Fullname { get; set; }
    }
    public class TM_Comunicate_Tracking_Type_ViewModel
    {
        [Key]
        public int CTT_Id { get; set; }
        public DateTime CTT_Create_Date { get; set; }
        public string CTT_User_Id_Fk { get; set; }
        public string CTT_User_FullName { get; set; }
        public string CTT_Comunicate_Tracking_Type_Name { get; set; }
    }

    public class TM_CM_Cut_Log_ViewModel
    {
        [Key]
        public int Cmcl_Id { get; set; }
        public int Cmcl_Machine_Assignment_Id_fk { get; set; }
        public string Cmcl_User_Id_fk { get; set; }
        public DateTime Cmcl_Insert_Db_Time { get; set; }
    }


    public class TM_CM_Cutting_Machine_ViewModel
    {
        [Key]
        public int Cmcm_Id { get; set; }
        public string Cmcm_Code { get; set; }
        public string Cmcm_Serial { get; set; }
        public string Cmcm_User_Id_Fk { get; set; }
        public Boolean Cmcm_Enable { get; set; }
        public int Cmcm_Warehouse_Id_Fk { get; set; }
        public DateTime? Cmcm_Updated_At { get; set; }
        public DateTime Cmcm_Insert_Db_Time { get; set; }
        public string Cmcm_Name { get; set; }
        public string User_FullName { get; set; }

    }


    //public class TM_CM_Cutting_Operators_ViewModel
    //{
    //    [Key]
    //    public int Cmco_Id { get; set; }
    //    public string Cmco_Name { get; set; }
    //    public string Cmco_User_Id_Fk { get; set; }
    //    public int Cmco_Warehouse_Id_Fk { get; set; }
    //    public DateTime? Cmco_Updated_At { get; set; }
    //    public DateTime Cmco_Insert_Db_Time { get; set; }
    //    public string User_FullName { get; set; }
    //    public string Cmco_Oprator_User_Id_Fk { get; set; }
    //    public string Oprator_User_FullName { get; set; } 

    //}
    public class TM_CM_Cutting_Operators_ViewModel
    {
        [Key]
        public int Cmco_Id { get; set; }
        public string Cmco_Name { get; set; }
        public string Cmco_User_Id_Fk { get; set; }
        public int Cmco_Warehouse_Id_Fk { get; set; }
        public DateTime? Cmco_Updated_At { get; set; }
        public DateTime Cmco_Insert_Db_Time { get; set; }
        public string User_FullName { get; set; }
        //public string Cmco_Oprator_User_Id_Fk { get; set; }
        public long Cmco_Oprator_User_Id_Fk { get; set; }
        public string Oprator_User_FullName { get; set; }

    }

    public class TM_CM_Machine_Assignment_ViewModel
    {
        [Key]
        public int Cmma_Id { get; set; }
        public string Cmma_User_Id_Fk { get; set; }
        public int Cmma_Warehouse_Id_Fk { get; set; }
        public int Cmma_Cutting_Machine_Id_Fk { get; set; }
        public int Cmma_Monitoring_Device_Id_Fk { get; set; }
        public int Cmma_Receiver_Device_Id_Fk { get; set; }
        public int Cmma_Cutting_Operators_Id_Fk { get; set; }
        public DateTime Cmma_Insert_Db_Time { get; set; }
        public DateTime? Cmma_Update_Db_Time { get; set; }
        public string User_FullName { get; set; }
        public string Warehouse_Name { get; set; }
        public string Cutting_Name { get; set; }
        public string Montoring_Name { get; set; }
        public string Reciver_Name { get; set; }
        public string Operator_Name { get; set; }
    }



    public class TM_CM_Monitoring_Device_ViewModel
    {
        [Key]
        public int Cmmd_Id { get; set; }
        public string Cmmd_User_Id_Fk { get; set; }
        public Boolean Cmmd_Enable { get; set; }
        public int Cmmd_Warehouse_Id_Fk { get; set; }
        public DateTime? Cmmd_Updated_At { get; set; }
        public DateTime Cmmd_Insert_Db_Time { get; set; }
        public string Cmmd_Name { get; set; }
        public string Cmmd_Code { get; set; }

        public string User_FullName { get; set; }
    }

    public class TM_CM_Receiver_Device_ViewModel
    {
        [Key]
        public int Cmrd_Id { get; set; }
        public string Cmrd_User_Id_Fk { get; set; }
        public int Cmrd_Warehouse_Id_Fk { get; set; }
        public DateTime? Cmrd_Updated_At { get; set; }
        public DateTime Cmrd_Insert_Db_Time { get; set; }
        public string Cmrd_Name { get; set; }
        public string Cmrd_Code { get; set; }
        public string User_FullName { get; set; } 

        
    }

    public class TM_CM_Warehouse_ViewModel
    {
        [Key]
        public int Cmw_Id { get; set; }
        public string Cmw_City { get; set; }
        public string Cmw_Address { get; set; }
        public string Cmw_User_Id_Fk { get; set; }
        public DateTime? Cmw_Updated_At { get; set; }
        public DateTime Cmw_Insert_Db_Time { get; set; }
        public string Cmw_Name { get; set; }
        public string User_FullName { get; set; } 
        
    }

    public class SalesIndex_List_viewmodelDashboard
    {
        [Key]
        public long SalesPersonId { get; set; }
        public string ShMonth { get; set; }
        public decimal? TotalNetPrice { get; set; }
    }
    public class TM_PartSetting_Grade_Steel_ViewModel
    {
        [Key]
        public int PSGS_ID { get; set; }
        public string PSGS_Code { get; set; }
        public DateTime PSGS_CreateDate { get; set; }
        public string PSGS_Title { get; set; }
        public string PSGS_Creator_User_Id_Fk { get; set; }
        public bool PSGS_IsDeleted { get; set; }
        public int PSGS_GradeId { get; set; }
        public int PSGS_SteelId { get; set; }
        public string PSGS_Creator_User_FullName { get; set; }
        public string PSGS_GradeName { get; set; }
        public string PSGS_SteelName { get; set; }
    }
    public class SalesIndex_List_viewmodelDashboard2
    {
        [Key]
        public long SalesPersonId { get; set; }
        public string ShMonth { get; set; }
        public decimal? TotalNetPrice_Sales { get; set; }
        public decimal? TotalQuantity_Sales { get; set; }
        public decimal? TotalNetPrice_Return { get; set; }
        public decimal? TotalQuantity_Return { get; set; }
    }
    public class SalesQuotation_viewmodel
    {
        [Key]
        public long BrokerRef { get; set; }
        public string BrokerName { get; set; }
        public string ShMonth { get; set; }
        public int? State1_Count { get; set; }
        public decimal? State1_Amount { get; set; }
        public int? State2_Count { get; set; }
        public decimal? State2_Amount { get; set; }
        public int? State3_Count { get; set; }
        public decimal? State3_Amount { get; set; }
        public int? State4_Count { get; set; }
        public decimal? State4_Amount { get; set; }
        public int? State5_Count { get; set; }
        public decimal? State5_Amount { get; set; }
        public int? State6_Count { get; set; }
        public decimal? State6_Amount { get; set; }
    }
    public class TM_Evaluation_Target_ViewModel
    {
        [Key]
        public int ET_ID { get; set; }
        public int ET_Year { get; set; }
        public int ET_Month { get; set; }
        public decimal ET_Target { get; set; }
        public DateTime ET_CreateDate { get; set; }
        public string ET_Creator_User_Id_Fk { get; set; }
        public string ET_Creator_User_FullName { get; set; }
        public bool ET_IsDeleted { get; set; }
        public decimal? ET_AvgPrice { get; set; }
    }

    public class TM_Process_Check_List_ViewModel 
    {
        [Key]
        public int PCH_Id { get; set; }
        public string PCH_User_Id_Fk { get; set; }
        public DateTime? PCH_Create_Date { get; set; }
        public string PCH_Title { get; set; }
        public int PCH_Action_Id_Fk { get; set; }
        public int PCH_Priority { get; set; }
        public string PCH_User_FullName { get; set; } 

    }

    public class TM_Store_Costs_ViewModel
    {
        [Key]
        public int Tra_Id { get; set; }
        public DateTime? Tra_Create_Date { get; set; }
        public string Tra_Customer_Name { get; set; }
        public string Tra_Car_Type_Name { get; set; }
        public string Tra_Driver_Name { get; set; }
        public string Tra_National_Code { get; set; }
        public string Tra_Driver_Mobile { get; set; }
        public string Tra_Car_Plaque { get; set; }
        public string Tra_Freight_Name { get; set; }
        public string Tra_Order_No { get; set; }
        public string Tra_Load_weight { get; set; }
        public DateTime? Tra_Enter_To_Stock_Date { get; set; }
        public string Tra_Enter_To_Stock_Time { get; set; }
        public string Tra_Exit_From_Stock_Time { get; set; }
        public string StoreName { get; set; }
        public string Tra_Wait_hour { get; set; }
        public string Tra_Responsible_Clearance_Name { get; set; }
        public string Tra_Scale_Weight { get; set; }
        public string Tra_Store_Description { get; set; }
        public string SC_Type { get; set; }
        public string SC_Description { get; set; }
        public decimal? Type1 { get; set; }
        public decimal? Type2 { get; set; }
        public decimal? Type3 { get; set; }
        public decimal? Type4 { get; set; }
        public decimal? Type5 { get; set; }
        public decimal? Type6 { get; set; }
    }
    public class Store_Costs
    {
        [Key]
        public string SC_Type { get; set; }
        public decimal? SC_Cost { get; set; }
        public string SC_Settlement_Type { get; set; }
        public string SC_Description { get; set; }
        public int? SC_Settlement_Type_Id { get; set; }
    }
    public class Branch_Indicator_viewmodel
    {
        [Key]
        public string Branch_Name { get; set; }
        public int? TotalLeads { get; set; }
        public int? LeadsWithStatus5 { get; set; }
        public decimal? PercentageOfStatus5 { get; set; }        
    }
    public class Clue_ViewModel
    {
        [Key]
        public int Prt_Id { get; set; }
        public string Prt_Show_Name { get; set; }
        public string Prt_Main_Tel { get; set; }
        public string Prt_Address { get; set; }
    }

    public class TM_Monitoring_All_Process_Status_ViewModel
    {
        [Key]
        public int FPS_Id { get; set; }
        public DateTime FPS_Create_Date { get; set; }
        public string FPS_User_Current_Id_Fk { get; set; }
        public string FPS_User_Current_User_FullName { get; set; }
        public string FPS_User_Previus_User_Id_Fk { get; set; }
        public string FPS_User_Previus_User_FullName { get; set; }
        public int FPS_Form_Code { get; set; }
        public int FPS_Form_Id_Fk { get; set; }
        public string FPS_Form_Name { get; set; }
        public int FPS_Current_Status_Value { get; set; }
        public string FPS_Current_Status_Title { get; set; }
        public int FPS_Previus_Status_Value { get; set; }
        public string FPS_Previus_Status_Title { get; set; }
        public DateTime FPS_Current_Status_Date { get; set; }
        public DateTime? FPS_Previus_Status_Date { get; set; }
        public string FPS_Action_Title { get; set; }
        public int FPS_Status_Change_Duration { get; set; }
        public int FPS_Previus_Record_Id_Fk { get; set; }
        public int FPS_Last_Record { get; set; } 
        public int FPS_Record_Id_Fk { get; set; }
        public int FPS_Staus_Change_Type { get; set; }
        public int FPS_Action_Id_Fk { get; set; }

        public string FPS_Record_Subject { get; set; }
    }
    public class FormulaBuilderVM
    {
        public string ShapeCode { get; set; }
        public string WeightTitle => "تعریف فرمول وزن";
        public string ExtraTitle => "قوانین اضافه‌وزن";
        public List<ParamRow> ParamRows { get; set; } = new List<ParamRow>();
        public List<ItemRow> WeightItems { get; set; } = new List<ItemRow>();
        public List<RuleRow> Rules { get; set; } = new List<RuleRow>();
    }

    public class ParamRow
    {
        public string ParamKey { get; set; }
        public string ParamLabel { get; set; }
        public string SourceType { get; set; }   // DB/USER/CONST
        public string SourceEntity { get; set; } // Material/Size/Kala/...
        public string SourceField { get; set; }  // PSM_Density / PSSI_Dimention1 ...
        public decimal? DefaultValue { get; set; }
        public bool IsRequired { get; set; } = true;
        public int SortOrder { get; set; } = 0;
    }

    public class ItemRow
    {
        public string Operator { get; set; }     // null برای آیتم اول
        public string ValueType { get; set; }    // PARAM/CONST
        public string ParamKey { get; set; }
        public decimal? ConstValue { get; set; }
    }

    public class RuleRow
    {
        public int Seq { get; set; }
        public string LeftType { get; set; }     // WEIGHT/PARAM/CONST
        public string LeftParamKey { get; set; }
        public decimal? LeftConst { get; set; }
        public string Comparator { get; set; }   // >,>=,<,<=,=,!=,BETW
        public string RightType { get; set; }    // PARAM/CONST
        public string RightParamKey { get; set; }
        public decimal? RightConst1 { get; set; }
        public decimal? RightConst2 { get; set; }
        public string ApplyMode { get; set; } = "SUM";
        public List<ItemRow> ActionItems { get; set; } = new List<ItemRow>(); // عبارت اقدام
    }

    // برای فرم محاسبه
    public class FormulaCalcVM
    {
        public int KalaId { get; set; }               // شناسه کالا
        public string ShapeCode { get; set; }         // کد شکل کالا
        public int PSF_ID { get; set; }               // شناسه فرمول فعال
        public List<CalcParamVM> Params { get; set; } = new List<CalcParamVM>(); // شامل USER و DB/CONST
        public decimal Weight { get; set; }
        public decimal ExtraWeight { get; set; }
        public decimal Total => Weight + ExtraWeight;
    }

    public class CalcParamVM
    {
        public string ParamKey { get; set; }
        public string ParamLabel { get; set; }
        public string SourceType { get; set; }  // DB/USER/CONST
        public string Value { get; set; }       // مقدار نهایی (برای DB/CONST readonly، برای USER ورودی کاربر)
        public bool IsReadOnly => SourceType != "USER";
    }
    public class TM_Comunicate_With_Customer_ViewModel_final_pagging
    {
        public List<TM_All_Comunicate_With_Customer_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    public class TM_Improgress_Projects_Research_Attachments_List_Query_ViewModel

    {
        public List<TM_Improgress_Projects_Research_Attachments_Query> TM_Improgress_Projects_Research_Attachments_List_Query_All { get; set; }

    }
    public class TM_Comunicate_With_HR_Attachments_List_Query_ViewModel

    {
        public List<TM_Comunicate_With_HR_Attachments_Query> TM_Comunicate_With_HR_Attachments_List_Query_All { get; set; }

    }
    public class TM_Jobs_Course_ViewModel

    {
        [Key]
        public int TJC_ID { get; set; }
        public int TJC_JobID_Ref { get; set; }
        public string Job_Full_Name { get; set; }
        public string TJC_Title { get; set; }
        public string TJC_Time { get; set; }
        public int TJC_Type { get; set; }
        public string TJC_UserID_Ref { get; set; }
        public string TJC_User_FullName { get; set; }
        public DateTime TJC_Create_Date { get; set; }
        public bool TJC_IsDeleted { get; set; }
    }
    public class E_Job_Applicant_Skill_ViewMdel

    {
        [Key]
        public int JAS_ID { get; set; }
        public int JAS_JobApplicant_ID { get; set; }
        public int JAS_Skill_ID { get; set; }
        public string JAS_Skill_Title { get; set; }
        public int JAS_Skill_Level { get; set; }
        public DateTime JAS_Date { get; set; }
    }
    public class TM_JobApplicant_Evaluation_ViewMdel
    {
        [Key]
        public int TJAE_Id { get; set; }
        public int TJAE_JobApplicant_Id_Ref { get; set; }
        public int TJAE_PartyId_Ref { get; set; }
        public DateTime? TJAE_Enter_Date { get; set; }
        public string TJAE_Enter_Date_Text { get; set; }
        public string TJAE_Part { get; set; }
        public int TJAE_Job_Id { get; set; }
        public string TJAE_User_Id_Ref { get; set; }
        public DateTime TJAE_CreateDate { get; set; }
        public string Skills { get; set; }
        public int TJAE_Status { get; set; }
        public string TJAE_Description { get; set; }
    }
    public class TM_JobApplicant_Evaluation_ViewMdel2
    {
        [Key]
        public int TJAE_Id { get; set; }
        public int TJAE_JobApplicant_Id_Ref { get; set; }
        public string Pr_FullName { get; set; }
        public string Pr_Field_Education { get; set; }
        public string Job_Full_Name { get; set; }
        public string userfullname { get; set; }
        public int TJAE_PartyId_Ref { get; set; }
        public DateTime? TJAE_Enter_Date { get; set; }
        public string TJAE_Part { get; set; }
        public int TJAE_Job_Id { get; set; }
        public string TJAE_User_Id_Ref { get; set; }
        public DateTime TJAE_CreateDate { get; set; }
        public int TJAE_Status { get; set; }
        public string TJAE_Description { get; set; }
        public bool TJAE_IsDeleted { get; set; }
    }
    public class Skill_ViewModel
    {
        public int JAS_Skill_ID { get; set; }
        public int JAS_Skill_Level { get; set; }
    }
    public class TM_Jobs_Course_Evaluation_ViewModel
    {
        [Key]
        public int TJCE_Id { get; set; }
        public int TJCE_JobApplicant_Evaluation_ID_Ref { get; set; }
        public string TJCE_Title { get; set; }
        public string TJCE_Time { get; set; }
        public int TJCE_Status { get; set; }
        public double TJCE_Score { get; set; }
        public string TJCE_Completion_Date { get; set; }
        public int TJCE_Type { get; set; }
    }

    public class TM_Jobs_Index_Evaluation_ViewModel
    {
        [Key]
        public int TJIE_Id { get; set; }
        public int TJIE_JobApplicant_Evaluation_ID_Ref { get; set; }
        public string TJIE_Title { get; set; }
        public int TJIE_Status { get; set; }
        public double TJIE_Score { get; set; }
    }
    public class SalesTotalTarget_Indicator_ViewModel
    {
        [Key]
        public int ShMonth { get; set; }
        public string Mode { get; set; }
        public decimal? Sales_KG { get; set; }
        public decimal? Sales_Other { get; set; }
        public decimal? Return_KG { get; set; }
        public decimal? Return_Other { get; set; }
        public decimal? RealQty { get; set; }
        public decimal? Target { get; set; }
        public decimal? Percent { get; set; }
        public decimal? Remain { get; set; }
    }
    public class TM_JobApplicant_Interview_Planning_ViewModel
    {
        [Key]
        public int TJAIP_Id { get; set; }
        public int TJAIP_JobApplicant_Id_Ref { get; set; }
        public string Pr_FullName { get; set; }
        public DateTime? TJAIP_Interview_Date { get; set; }
        public string TJAIP_Interview_Date_Text { get; set; }
        public string TJAIP_Interview_Time { get; set; }
        public bool TJAIP_IsPresent { get; set; }
        public string TJAIP_Interview_Description { get; set; }
        public string TJAIP_User_Id_Ref { get; set; }
        public string User_FullName { get; set; }
        public DateTime TJAIP_CreateDate { get; set; }
        public bool TJAIP_IsDeleted { get; set; }
    }
    public class TM_JobApplicant_Interview_ViewModel
    {
        [Key]
        public int TJAI_Id { get; set; }
        public int TJAIP_Id_Ref { get; set; }
        public string Pr_FullName { get; set; }
        public string TJAI_Interviewer_Id_Ref { get; set; }
        public string TJAI_Interviewer_FullName { get; set; }
        public string TJAI_Interview_Description { get; set; }
        public int TJAI_View { get; set; }
        public DateTime TJAI_CreateDate { get; set; }
        public string TJAI_User_Id_Ref { get; set; }
        public string User_FullName { get; set; }
        public bool TJAI_IsDeleted { get; set; }
    }

    public class TM_Buy_Party_Main_ViewModel
    {
        [Key]
        public int Prt_Id { get; set; }
        public int Prt_P_C { get; set; }
        public int Prt_Type { get; set; }
        public int Prt_Gender { get; set; }
        public string Prt_First_Name { get; set; }
        public string Prt_Last_Name { get; set; }
        public string Prt_Company_Name { get; set; }
        public string Prt_Person_NationalID { get; set; }
        public string Prt_Company_NationalID { get; set; }
        public string Prt_Nationality { get; set; }
        public string Prt_Religion { get; set; }
        public string Prt_IDNumber { get; set; }
        public string Prt_IDSerial { get; set; }
        public string Prt_FatherName { get; set; }
        public int Prt_BirthPlace_Id_Fk { get; set; }
        public DateTime? Prt_BirthDate { get; set; }
        public DateTime? Prt_IssuanceDate { get; set; }
        public int Prt_IssuancePlace_Id_Fk { get; set; }
        public string Prt_LastModifier_User_Id_Fk { get; set; }
        public DateTime Prt_LastModificationDate { get; set; }
        public string Prt_Mobile_Tel { get; set; }
        public string Prt_Main_Tel { get; set; }
        public string Prt_Office_Tel { get; set; }
        public string Prt_Factory_Tel { get; set; }
        public string Prt_Internal_Tel { get; set; }
        public string Prt_Fax_Tel { get; set; }
        public string Prt_Email { get; set; }
        public string Prt_WebSite { get; set; }
        public int Prt_Post { get; set; }
        public string Prt_Post_Title { get; set; }
        public int Prt_Last_Status { get; set; }
        public int Prt_Industry_Id_Fk { get; set; }
        public int Prt_Sub_Industry_Id_Fk { get; set; }
        public string Prt_Request_Product_Name { get; set; }
        public string Prt_Request_Product_Type { get; set; }
        public int Prt_Country_Id_Fk { get; set; }
        public int Prt_State_Id_Fk { get; set; }
        public int Prt_City_Id_Fk { get; set; }
        public int Prt_Area_Id_Fk { get; set; }
        public string Prt_PostCode { get; set; }
        public string Prt_Address { get; set; }
        public string Prt_Description { get; set; }
        public string Prt_Creator_User_Id_Fk { get; set; }
        public long Prt_By_User_Id_Fk { get; set; }
        public DateTime? Prt_Create_Date { get; set; }
        public string Prt_User_First_Name { get; set; }
        public string Prt_User_Last_Name { get; set; }
        public string Branch_Name { get; set; }
        public int? Prt_Buy_Model { get; set; }
        public int? Prt_Buy_Amount { get; set; }
        public int? Prt_Parish_Id_Fk { get; set; }
        public string persons { get; set; }
        public string Campains { get; set; }
        public string tels { get; set; }
        public string Address { get; set; }
        public string Prt_Instagram { get; set; }
        public string Prt_WhatsApp { get; set; }
        public string Prt_Telegram { get; set; }
        public string Prt_RegistrationNumber { get; set; }
        public string Prt_Company_Owner { get; set; }
        public string Prt_Company_Owner_Tel { get; set; }
        public DateTime? Prt_RegistrationDate { get; set; }
        public string Prt_RegistrationDate_Text { get; set; }
        public string Prt_Buy_Sell_Type { get; set; }
        public string Prt_Buy_Sell_Type_Text { get; set; }
        public string State_Name { get; set; }
        public int? Prt_Type_Ownership { get; set; }
        public int? Prt_Settlement_Type { get; set; }
    }
    public class TM_Buy_Party_Main_Query
    {
        [Key]
        public int Prt_Id { get; set; }
        public int Prt_P_C { get; set; }
        public int Prt_Type { get; set; }
        public int Prt_Gender { get; set; }
        public string Prt_First_Name { get; set; }
        public string Prt_Last_Name { get; set; }
        public string Prt_Company_Name { get; set; }
        public string Prt_Person_NationalID { get; set; }
        public string Prt_Company_NationalID { get; set; }
        public string Prt_Nationality { get; set; }
        public string Prt_Religion { get; set; }
        public string Prt_IDNumber { get; set; }
        public string Prt_IDSerial { get; set; }
        public string Prt_FatherName { get; set; }
        public int Prt_BirthPlace_Id_Fk { get; set; }
        public DateTime? Prt_BirthDate { get; set; }
        public DateTime? Prt_IssuanceDate { get; set; }
        public int Prt_IssuancePlace_Id_Fk { get; set; }
        public string Prt_LastModifier_User_Id_Fk { get; set; }
        public DateTime Prt_LastModificationDate { get; set; }
        public string Prt_Mobile_Tel { get; set; }
        public string Prt_Main_Tel { get; set; }
        public string Prt_Office_Tel { get; set; }
        public string Prt_Factory_Tel { get; set; }
        public string Prt_Internal_Tel { get; set; }
        public string Prt_Fax_Tel { get; set; }
        public string Prt_Email { get; set; }
        public string Prt_WebSite { get; set; }
        public int Prt_Post { get; set; }
        public string Prt_Post_Title { get; set; }
        public int Prt_Last_Status { get; set; }
        public int Prt_Industry_Id_Fk { get; set; }
        public int Prt_Sub_Industry_Id_Fk { get; set; }
        public string Prt_Request_Product_Name { get; set; }
        public string Prt_Request_Product_Type { get; set; }
        public int Prt_Country_Id_Fk { get; set; }
        public int Prt_State_Id_Fk { get; set; }
        public int Prt_City_Id_Fk { get; set; }
        public int Prt_Area_Id_Fk { get; set; }
        public string Prt_PostCode { get; set; }
        public string Prt_Address { get; set; }
        public string Prt_Description { get; set; }
        public string Prt_Creator_User_Id_Fk { get; set; }
        public long Prt_By_User_Id_Fk { get; set; }
        public DateTime? Prt_Create_Date { get; set; }
        public string Prt_User_First_Name { get; set; }
        public string Prt_User_Last_Name { get; set; }
        public int? Prt_Parish_Id_Fk { get; set; }
        public string Branch_Name { get; set; }
        public int? Prt_Buy_Model { get; set; }
        public int? Prt_Buy_Amount { get; set; }
        public string Prt_Instagram { get; set; }
        public string Prt_WhatsApp { get; set; }
        public string Prt_Telegram { get; set; }
        public string Prt_RegistrationNumber { get; set; }
        public string Prt_Company_Owner { get; set; }
        public string Prt_Company_Owner_Tel { get; set; }
        public DateTime? Prt_RegistrationDate { get; set; }
        public string Prt_Buy_Sell_Type { get; set; }
        public string Prt_Buy_Sell_Type_Text { get; set; }
        public string State_Name { get; set; }
        public int? Prt_Type_Ownership { get; set; }
        public int? Prt_Settlement_Type { get; set; }
    }
    public class TM_Buy_Party_Main_ViewModel_pagging
    {
        public List<TM_Buy_Party_Main_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class Party_Buy_Address_ViewModel
    {
        public int? Address_Type_Id_Fk { get; set; }
        public string Address_Type { get; set; }
        public string Address_Text { get; set; }
        public int? Country_Id_Fk { get; set; }
        public string Country_Name { get; set; }
        public int? State_Id_Fk { get; set; }
        public string State_Name { get; set; }
        public int? City_Id_Fk { get; set; }
        public string City_Name { get; set; }
        public int? Area_Id_Fk { get; set; }
        public string Area_Name { get; set; }
        public int? Parish_Id_Fk { get; set; }
        public string Parish_Name { get; set; }
        public string PostCode { get; set; }

    }
    public class Party_Buy_Address_ViewModel3
    {
        public int PA_Id { get; set; }
        public int PA_Party_Id_Fk { get; set; }
        public string PA_Address_Type { get; set; }
        public string PAT_Title { get; set; }
        public string PA_Address_Text { get; set; }
        public string PA_Creator_User_Id_Fk { get; set; }
        public DateTime PA_Create_Date { get; set; }
        public int PA_FormCode { get; set; }
        public int? PA_Country_Id_Fk { get; set; }
        public string Country_Name { get; set; }
        public int? PA_State_Id_Fk { get; set; }
        public string State_Name { get; set; }
        public int? PA_City_Id_Fk { get; set; }
        public string City_Name { get; set; }
        public int? PA_Area_Id_Fk { get; set; }
        public string Area_Name { get; set; }
        public int? PA_Parish_Id_Fk { get; set; }
        public string Parish_Name { get; set; }
        public string PostCode { get; set; }
    }
    public class Party_Buy_ViewModel
    {
        [Key]
        [Display(Name = "شناسه شخص/شرکت")]
        public long PartyID { get; set; }
        [Display(Name = "نام کامل")]
        public string FullName { get; set; }
        [Display(Name = "کد ملی")]
        public string NationalID { get; set; }
        [Display(Name = "تلفن همراه")]
        public string Mobile { get; set; }
        [Display(Name = "شماره شخص/شرکت")]
        public string Number { get; set; }
        [Display(Name = "تاریخ ایجاد")]
        public DateTime CreationDate { get; set; }
        [Display(Name = "تعداد درخواست خرید")]
        public int? countofpr { get; set; }
        [Display(Name = "تعداد فاکتور خرید")]
        public int? countofpri { get; set; }
        [Display(Name = "تعداد برگشت از خرید")]
        public int? countofrpri { get; set; }
        [Display(Name = "خرید 1400")]
        public decimal? list1400 { get; set; }
        [Display(Name = "خرید 1401")]
        public decimal? list1401 { get; set; }
        [Display(Name = "خرید 1402")]
        public decimal? list1402 { get; set; }
        [Display(Name = "خرید 1403")]
        public decimal? list1403 { get; set; }
        [Display(Name = "خرید 1404")]
        public decimal? list1404 { get; set; }
    }
    public class TM_Jobs_Course_ViewModel2

    {
        [Key]
        public int TJC_ID { get; set; }
        public string TJC_JobID_Ref { get; set; }
        public string Job_Full_Name { get; set; }
        public string TJC_Title { get; set; }
        public string TJC_Time { get; set; }
        public int TJC_Type { get; set; }
        public string TJC_UserID_Ref { get; set; }
        public string TJC_User_FullName { get; set; }
        public DateTime TJC_Create_Date { get; set; }
        public bool TJC_IsDeleted { get; set; }
    }
    public class TM_Buy_Clue_Attachments_List_Query_ViewModel

    {
        public List<TM_Buy_Clue_Attachments_Query> TM_Buy_Clue_Attachments_List_Query_All { get; set; }

    }

    public class Excell_Clue_Inquiry
    {
        [Key]
        public int Prt_Id { get; set; }
        public int Prt_P_C { get; set; }
        public string Prt_Show_Name { get; set; }
        public string Prt_Company_Name { get; set; }
        public string Prt_Last_Name { get; set; }
        public string Prt_First_Name { get; set; }
        public string CFU_Follower_User_Id_Fk { get; set; }
        public string CFU_Follower_UserName { get; set; }
        public int? CFU_Area_Id { get; set; }
        public int? CFU_Area_Code { get; set; }
        public string CFU_Area_Name { get; set; }
        public string Act_Body { get; set; }
        public DateTime Act_Create_Date { get; set; }
        public string Act_Worker_Id_Fk { get; set; }
        public int? Act_Tsk_Reference_Type_Id_Fk { get; set; }
        public string Act_Worker_UserName { get; set; }
        public string CAA_Area_Name { get; set; }
        public string Act_Result { get; set; }
        public DateTime? Act_Result_Date { get; set; }
    }
    public class TM_Education_Field_ViewModel
    {
        [Key]
        public int Edu_Id { get; set; }
        public string Edu_Name { get; set; }
        public bool Is_Deleted { get; set; }
        public DateTime? Edu_Create_Date { get; set; }
        public string Edu_Create_User_Id { get; set; }
        public string Edu_FullName { get; set; }


    }
    public class TM_Request_Advice_ViewModel
    {
        [Key]
        public int RA_Id { get; set; }

        public string RA_RequesterName_User_Id { get; set; }

        public string RA_RequesterName { get; set; }

        public string RA_RequestType { get; set; }

        public string RA_ConsultationComment { get; set; }

        public byte RA_Statuse { get; set; }
        public DateTime? RA_Create_Date { get; set; }
        public string RA_Create_User_Id { get; set; }
        public string RA_FullName { get; set; }
        public bool Is_Deleted { get; set; }
        public string RA_Description { get; set; }
    }
    public class Monthly_LC_Sales_ViewModel
    {
        public short PersianYear { get; set; }
        public byte PersianMonth { get; set; }
        public string PersianMonthName { get; set; }
        public decimal TotalPrice { get; set; }
    }
    public class TM_Moving_Roles_ViewModel
    {
        public int MR_Id { get; set; } //identity


        [Required(ErrorMessage = "نام کاربر جا به جا شونده الزامی است")]
        public string MR_User_Id { get; set; }
        public string MR_MovingUser { get; set; }

        [Required(ErrorMessage = "سمت فعلی الزامی است")]
        public string MR_Current_Role { get; set; }

        [Required(ErrorMessage = "سمت پیشنهادی الزامی است")]
        public string MR_Suggest_Role { get; set; }

        [Required(ErrorMessage = "برنامه جا به جایی الزامی است")]
        public string MR_Moving_Plan { get; set; }

        public string MR_Description { get; set; }

        public string MR_RegistererId { get; set; }
        public string MR_RegistererName { get; set; }

        [Required(ErrorMessage = "تاریخ الزامی است")]
        public DateTime MR_Register_Date { get; set; }

        //public string MR_Register_Shamsi_Date { get; set; }

        public bool MR_Is_Deleted { get; set; }

    }
    //Branches Request
    public class TM_Branches_Request_ViewModel
    {
        public int BR_ID { get; set; }


        [Required(ErrorMessage = "نام درخواست کننده الزامی است")]
        public string BR_RequesterID { get; set; }
        public string BR_RequesterName { get; set; }

        public string BR_Registerer_ID { get; set; }
        public string BR_RegistererName { get; set; }

        [Required(ErrorMessage = " عنوان الزامی است")]
        public string BR_Title { get; set; }

        public string BR_Customer_Name { get; set; }

        //foreign key from branchesTable
        [Required(ErrorMessage = "شعبه الزامی است")]
        [Range(1, int.MaxValue, ErrorMessage = "لطفاً شعبه را انتخاب کنید.")]
        public int BR_Branch_FK { get; set; }
        public string BR_Branch_Name { get; set; }

        public string BR_Reason { get; set; }

        public string BR_Description { get; set; }

        public int BR_Status { get; set; }


        public string BR_Review_Result { get; set; }

        public DateTime BR_Register_Date { get; set; }

        public bool BR_IsDeleted { get; set; }
    }

    public class TM_Branches_Requests_ViewModel_pagging
    {
        public List<TM_Branches_Request_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Educations_Book_Delivery_ViewModel
    {
        [Key]
        public int EBD_Id { get; set; }

        public int EBD_BookId { get; set; }
        public string Edu_Book_Name { get; set; }
        public DateTime? EBD_BookDeliveryDate { get; set; }
        public string EBD_BookDeliveryDate_text { get; set; }
        public string EBD_BookDeliveryUserId { get; set; }
        public string BookDeliveryUser_FullName { get; set; }
        public string EBD_CreateUserId { get; set; }
        public string User_FullName { get; set; }

        public DateTime? EBD_CreateDate { get; set; }

        //14050814
        public string EBD_BookReturnDate_text { get; set; }
        public DateTime? EBD_BookReturnDate { get; set; }
        public int? EBD_Status { get; set; }
        public int? EBD_BookType { get; set; }
        public string EBD_Receiver_Unit_Name { get; set; }



        public bool EBD_IsDeleted { get; set; }

    }
    public class TM_TaxLaws_ViewModel
    {
        [Key]
        public int Tax_Id { get; set; }
        public string Tax_LawSubject { get; set; }
        public string Tax_LawArticle { get; set; }
        public string Tax_Clause { get; set; }
        public string Tax_LawDescription { get; set; }
        public int? Tax_Organizational_Units_Fk { get; set; }
        public string PartName { get; set; }
        public string Tax_UsageDescription { get; set; }
        public DateTime? Tax_CreatedDate { get; set; }
        public string Tax_CreatedBy { get; set; }
        public bool Tax_IsDeleted { get; set; }
        public string Tax_Created_FullName { get; set; }
    }


    public class TM_TaxLaws_ViewModel_pagging
    {
        public List<TM_TaxLaws_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    public class TM_Insurance_Laws_ViewModel
    {
        [Key]
        public int Tax_Id { get; set; }
        public string Tax_LawSubject { get; set; }
        public string Tax_LawArticle { get; set; }
        public string Tax_Clause { get; set; }
        public string Tax_LawDescription { get; set; }
        public int? Tax_Organizational_Units_Fk { get; set; }
        public string PartName { get; set; }
        public string Tax_UsageDescription { get; set; }
        public DateTime? Tax_CreatedDate { get; set; }
        public string Tax_CreatedBy { get; set; }
        public bool Tax_IsDeleted { get; set; }
        public string Tax_Created_FullName { get; set; }
    }

    public class TM_Insurance_Laws_ViewModel_pagging
    {
        public List<TM_Insurance_Laws_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    public class TM_Customs_Laws_ViewModel
    {
        [Key]
        public int Tax_Id { get; set; }
        public string Tax_LawSubject { get; set; }
        public string Tax_LawArticle { get; set; }
        public string Tax_Clause { get; set; }
        public string Tax_LawDescription { get; set; }
        public int? Tax_Organizational_Units_Fk { get; set; }
        public string PartName { get; set; }
        public string Tax_UsageDescription { get; set; }
        public DateTime? Tax_CreatedDate { get; set; }
        public string Tax_CreatedBy { get; set; }
        public bool Tax_IsDeleted { get; set; }
        public string Tax_Created_FullName { get; set; }
    }

    public class TM_Customs_Laws_ViewModel_pagging
    {
        public List<TM_Customs_Laws_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }


    public class TM_Legal_Laws_ViewModel
    {
        [Key]
        public int Tax_Id { get; set; }
        public string Tax_LawSubject { get; set; }
        public string Tax_LawArticle { get; set; }
        public string Tax_Clause { get; set; }
        public string Tax_LawDescription { get; set; }
        public int? Tax_Organizational_Units_Fk { get; set; }
        public string PartName { get; set; }
        public string Tax_UsageDescription { get; set; }
        public DateTime? Tax_CreatedDate { get; set; }
        public string Tax_CreatedBy { get; set; }
        public bool Tax_IsDeleted { get; set; }
        public string Tax_Created_FullName { get; set; }
    }


    public class TM_Legal_Laws_ViewModel_pagging
    {
        public List<TM_Legal_Laws_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Leadership_Styles_ViewModel
    {
        [Key]
        public int LS_Id { get; set; }
        public String LS_LeadershipModel { get; set; }
        public String LS_Description { get; set; }
        public String LS_CreateUserId_FK { get; set; }
        public string User_FullName { get; set; }
        public DateTime? LS_CreateDate { get; set; }
        public bool LS_IsDeleted { get; set; }

    }
    public class TM_Leadership_Styles_pagging
    {
        public List<TM_Leadership_Styles_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class Settlement_Period_ViewModel
    {
        [Key]
        public int SP_Id { get; set; }
        [Display(Name = "عنوان")]

        public String SP_Subject { get; set; }
        [Display(Name = "توضیحات")]
        public String SP_Description { get; set; }
        [Display(Name = "فعال")]
        public bool SP_Active { get; set; }

        public String SP_CreateUserId_FK { get; set; }
        [Display(Name = "تاریخ ثبت")]
        public DateTime? SP_CreateDate { get; set; }
        public bool SP_IsDeleted { get; set; }

        public String SP_CreateUserName { get; set; }
        public string Id { get; set; }

        public string UserName { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }
        [Display(Name = "کاربر ثبت کننده")]
        public string FullName => FirstName + " " + LastName;
    }
    public class TM_Product_Category_ViewModel
    {
        [Key]
        public int PC_ID { get; set; }
        public string PC_Name { get; set; }
        public DateTime? PC_CreateDate { get; set; }
        public string PC_Creator_User_Id_Fk { get; set; }
        public string PC_User_FullName { get; set; }
        public int? PC_Parent_Product_Category_Id_Fk { get; set; }
        public string Parent_Product_Category_Name { get; set; }
        public bool PC_IsDeleted { get; set; }
        //public int? ClueCount { get; set; }
        //public int? CustomerCount { get; set; }
    }
    public class TM_AllExpert_ViewModel
    {
        [Key]
        public int ExpertID { get; set; }
        public string Expert_FullName { get; set; }
        public string Expert_User_ID { get; set; }
        public long? Expert_Party_ID { get; set; }
        public long? Expert_Broker_ID { get; set; }
        public int? Expert_Type { get; set; }
        public int? Expert_Level { get; set; }
        public int? ParentExpertID { get; set; }
        public DateTime? Expert_CreateDate { get; set; }
        public string Expert_Creator_User_Id_Fk { get; set; }
        public string Expert_User_FullName { get; set; }
        public string SupervisorName { get; set; }
        public string SupervisorUser { get; set; }
        public string ManagerName { get; set; }
        public string ManagerUser { get; set; }
        public bool Expert_IsActive { get; set; }
        public string KalaGroups { get; set; }
    }
    public class TM_Site_Basic_Information_ViewModel
    {
        [Key]
        public int SBI_Id { get; set; }
        public string SBI_Title { get; set; }
        public DateTime? SBI_Created_Date { get; set; }
        public string SBI_Created_By_FK { get; set; }
        public bool SBI_Is_Deleted { get; set; }
        public string SBI_Created_FullName { get; set; }
        public int SBI_Type { get; set; }
    }

    public class TM_Site_Basic_Information_ViewModel_pagging
    {
        public List<TM_Site_Basic_Information_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Collaborative_Groups_ViewModel
    {
        [Key]
        public int CG_Id { get; set; }
        public string CG_Group_Name { get; set; }
        public string CG_Department_Name { get; set; }
        public string CG_Group_Objective { get; set; }
        public string CG_Responsible_UserId_FK { get; set; }
        public int? CG_Status { get; set; }
        public DateTime? CG_Created_Date { get; set; }
        public string CG_CreatedBy_FK { get; set; }
        public bool CG_IsDeleted { get; set; }
        public string CG_Created_FullName { get; set; }
        public string CG_Responsible_FullName { get; set; }
    }

    public class TM_Collaborative_Groups_ViewModel_pagging
    {
        public List<TM_Collaborative_Groups_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Expert_Product_Category_ViewModel
    {
        public int EPC_Product_Category_Id_Fk { get; set; }
        public int EPC_Sub_Product_Category_Id_Fk { get; set; }
    }
    public class TM_Expert_Product_Category_ViewModel2
    {
        [Key]
        public int EPC_Id { get; set; }
        public int EPC_Expert_Id_Fk { get; set; }
        public int EPC_Product_Category_Id_Fk { get; set; }
        public int EPC_Sub_Product_Category_Id_Fk { get; set; }
        public DateTime? EPC_CreateDate { get; set; }
        public string EPC_Creator_User_Id_Fk { get; set; }
        public string EPC_Product_Category_Name { get; set; }
        public string EPC_Sub_Product_Category_Name { get; set; }

    }
    public class TM_Educations_Certificate_ViewModel
    {
        [Key]
        public int TEC_Id { get; set; }

        public String TEC_FirstName { get; set; }
        public String TEC_LastName { get; set; }
        public String TEC_Post { get; set; }
        public byte TEC_Status { get; set; }
        public int TEC_TJCE_Id_FK { get; set; }
        public String TEC_Titel { get; set; }
        public String TEC_CreateUserId_FK { get; set; }
        public string User_FullName { get; set; }
        public DateTime? TEC_CreateDate { get; set; }
        public bool TEC_IsDeleted { get; set; }

    }
    public class TM_Educations_Certificate_pagging
    {
        public List<TM_Educations_Certificate_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    public class TM_HR_Physical_Illenss_ViewModel
    {
        [Key]
        public int PI_Id { get; set; }
        public String PI_Name_User_Id_FK { get; set; }
        public String PersonelName { get; set; }
        public int PI_Safty_RT_Id_FK { get; set; }
        public String RT_Name { get; set; } 
        public String RT_Description { get; set; }
        public String PI_Description { get; set; }
        public String PI_Create_User_Id_FK { get; set; }
        public string User_FullName { get; set; }
        public DateTime? PI_Create_Date { get; set; }
        public bool PI_IsDeleted { get; set; }
        public DateTime? PI_LastVisit_Date { get; set; }
        public string PI_LastVisit_Date_Text { get; set; }

    }

    public class TM_HR_Physical_Illenss_pagging
    {
        public List<TM_HR_Physical_Illenss_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    public class TM_Adver_Book_ViewModel
    {
        [Key]
        public int RT_Id { get; set; }
        public DateTime RT_Create_Date { get; set; }
        public string RT_Create_User_Id { get; set; }
        public string RT_Name { get; set; }
        public string RT_Subject { get; set; }
        public string RT_Body { get; set; }
        public string RT_Description { get; set; }
        public int RT_Status { get; set; }
        public int RT_Type { get; set; }
        public DateTime? RT_Date1 { get; set; }
        public string RT_Date1_Text { get; set; }
        public DateTime? RT_Date2 { get; set; }
        public string RT_Date2_Text { get; set; }
        public string RT_Text1 { get; set; }
        public string RT_Text2 { get; set; }
        public int RT_Select1 { get; set; }
        public int RT_Select2 { get; set; }
        public string RT_Saver_FullName { get; set; }
        public bool RT_IsDeleted { get; set; }

    }
    public class TM_Adver_Book_pagging
    {
        public List<TM_Adver_Book_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Adver_NewsSite_ViewModel
    {
        [Key]
        public int RT_Id { get; set; }
        public DateTime RT_Create_Date { get; set; }
        public string RT_Create_User_Id { get; set; }
        public string RT_Name { get; set; }
        public string RT_Subject { get; set; }
        public string RT_Body { get; set; }
        public string RT_Description { get; set; }
        public int RT_Status { get; set; }
        public int RT_Type { get; set; }
        public DateTime? RT_Date1 { get; set; }
        public string RT_Date1_Text { get; set; }
        public DateTime? RT_Date2 { get; set; }
        public string RT_Date2_Text { get; set; }
        public string RT_Text1 { get; set; }
        public string RT_Text2 { get; set; }
        public int RT_Select1 { get; set; }
        public int RT_Select2 { get; set; }
        public string RT_Saver_FullName { get; set; }
        public bool RT_IsDeleted { get; set; }

    }
    public class TM_Adver_NewsSite_pagging
    {
        public List<TM_Adver_NewsSite_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    public class OPM_chat_room_ViewModel  
    {
        [Key]
        public long chat_room_id { get; set; }
        public long company_id { get; set; }
        public string room_name { get; set; } 
        public string room_key { get; set; }
        public DateTime updated_date { get; set; } 
        public Boolean leave_room { get; set; }
        public Boolean admin_only_chat { get; set; } 
        public string pin_message { get; set; }
        

    }

    public class OPM_om_user_master_ViewModel 
    {
        [Key]
        public long user_id { get; set; }
   
        public string display_name { get; set; } 
        
    }
    public class TM_Adver_Foreign_exhibition_ViewModel
    {
        [Key]
        public int RT_Id { get; set; }
        public DateTime? RT_Create_Date { get; set; }
        public string RT_Create_User_Id { get; set; }
        public string RT_Name { get; set; }
        public string RT_Subject { get; set; }
        public string RT_Body { get; set; }
        public string RT_Description { get; set; }
        public int RT_Status { get; set; }
        public int RT_Type { get; set; }
        public DateTime? RT_Date1 { get; set; }
        public string RT_Date1_Text { get; set; }
        public DateTime? RT_Date2 { get; set; }
        public string RT_Date2_Text { get; set; }
        public string RT_Text1 { get; set; }
        public string RT_Text2 { get; set; }
        public int RT_Select1 { get; set; }
        public int RT_Select2 { get; set; }
        public bool AFE_IsDeleted { get; set; }
        public string RT_Created_FullName { get; set; }
        public string RT_Country_Name { get; set; }
    }

    public class TM_Adver_Foreign_exhibition_ViewModel_pagging
    {
        public List<TM_Adver_Foreign_exhibition_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    public class TM_Adver_Indoor_exhibition_ViewModel
    {
        [Key]
        public int RT_Id { get; set; }
        public DateTime? RT_Create_Date { get; set; }
        public string RT_Create_User_Id { get; set; }
        public string RT_Name { get; set; }
        public string RT_Subject { get; set; }
        public string RT_Body { get; set; }
        public string RT_Description { get; set; }
        public int RT_Status { get; set; }
        public int RT_Type { get; set; }
        public DateTime? RT_Date1 { get; set; }
        public string RT_Date1_Text { get; set; }
        public DateTime? RT_Date2 { get; set; }
        public string RT_Date2_Text { get; set; }
        public string RT_Text1 { get; set; }
        public string RT_Text2 { get; set; }
        public int RT_Select1 { get; set; }
        public int RT_Select2 { get; set; }
        public bool AFI_Indoor_IsDeleted { get; set; }
        public string RT_Created_FullName { get; set; }
        public string RT_State_Name { get; set; }
    }

    public class TM_Adver_Indoor_exhibition_ViewModel_pagging
    {
        public List<TM_Adver_Indoor_exhibition_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Amount_Service_Commitment_ViewModel_Query
    {
        [Key]
        public int ASC_Id { get; set; }
        public string ASC_Personnel_Name_FK { get; set; }
        public string ASC_Skill_Acquired { get; set; }
        public string ASC_Amount_Commitment { get; set; }
        public DateTime? ASC_Date_Of_Skill_Acquisition { get; set; }
        public int? ASC_Status { get; set; }
        public string ACS_CreatedBy_FK { get; set; }
        public DateTime? ASC_Created_Date { get; set; }
        public bool ASC_IsDeleted { get; set; }
        public string ASC_Personnel_FullName { get; set; }
        public string ASC_Created_FullName { get; set; }
    }

    public class TM_Amount_Service_Commitment_ViewModel
    {
        [Key]
        public int ASC_Id { get; set; }
        public string ASC_Personnel_Name_FK { get; set; }
        public string ASC_Skill_Acquired { get; set; }
        public string ASC_Amount_Commitment { get; set; }
        public DateTime? ASC_Date_Of_Skill_Acquisition { get; set; }
        public int? ASC_Status { get; set; }
        public string ACS_CreatedBy_FK { get; set; }
        public DateTime? ASC_Created_Date { get; set; }
        public bool ASC_IsDeleted { get; set; }
        public string ASC_Date_Skill_Text { get; set; }
        public string ASC_Personnel_FullName { get; set; }
        public string ASC_Created_FullName { get; set; }
    }

    public class TM_Amount_Service_Commitment_ViewModel_pagging
    {
        public List<TM_Amount_Service_Commitment_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Document_Corrections_ViewModel
    {

        [Key]
        public int DC_Id { get; set; }
        public string DC_Document_Number { get; set; }
        public string DC_Reason { get; set; }
        public int DC_Status { get; set; }
        public string DC_CreatedBy_FK { get; set; }
        public DateTime? DC_Created_Date { get; set; }
        public bool DC_IsDeleted { get; set; }
        public string DC_Created_FullName { get; set; }
    }

    public class TM_Document_Corrections_ViewModel_pagging
    {
        public List<TM_Document_Corrections_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Supplier_Product_Category_ViewModel2
    {
        [Key]
        public int SPC_Id { get; set; }
        public long SPC_Supplier_PartyId_Fk { get; set; }
        public int SPC_Product_Category_Id_Fk { get; set; }
        public int SPC_Sub_Product_Category_Id_Fk { get; set; }
        public DateTime? SPC_CreateDate { get; set; }
        public string SPC_Creator_User_Id_Fk { get; set; }
        public string SPC_Product_Category_Name { get; set; }
        public string SPC_Sub_Product_Category_Name { get; set; }

    }
    public class TM_Customer_Product_Category_ViewModel2
    {
        [Key]
        public int CPC_Id { get; set; }
        public long CPC_Customer_PartyId_Fk { get; set; }
        public int CPC_Product_Category_Id_Fk { get; set; }
        public int CPC_Sub_Product_Category_Id_Fk { get; set; }
        public DateTime? CPC_CreateDate { get; set; }
        public string CPC_Creator_User_Id_Fk { get; set; }
        public string CPC_Product_Category_Name { get; set; }
        public string CPC_Sub_Product_Category_Name { get; set; }

    }
    public class TM_Income_Visit_Parts_ViewModel_Query
    {
        [Key]
        public int IVP_Id { get; set; }
        public int IVP_Part_Id_FK { get; set; }
        public string IVP_Momayez_Id_Fk { get; set; }
        public DateTime? IVP_Income_Date { get; set; }
        public DateTime? IVP_End_Date { get; set; }
        public string IVP_Description { get; set; }
        public string IVP_Done_Works { get; set; }
        public int IVP_Status { get; set; }
        public DateTime? IVP_Created_Date { get; set; }
        public string IVP_CreatedBy_FK { get; set; }
        public bool IVP_IsDeleted { get; set; }
        public string IVP_Part_Name { get; set; }
        public string IVP_Created_FullName { get; set; }
        public string IVP_Momayez_FullName { get; set; }
    }

    public class TM_Income_Visit_Parts_ViewModel
    {
        [Key]
        public int IVP_Id { get; set; }
        public int IVP_Part_Id_FK { get; set; }
        public string IVP_Momayez_Id_Fk { get; set; }
        public DateTime? IVP_Income_Date { get; set; }
        public DateTime? IVP_End_Date { get; set; }
        public string IVP_Description { get; set; }
        public string IVP_Done_Works { get; set; }
        public int IVP_Status { get; set; }
        public DateTime? IVP_Created_Date { get; set; }
        public string IVP_CreatedBy_FK { get; set; }
        public bool IVP_IsDeleted { get; set; }
        public string IVP_Part_Name { get; set; }
        public string IVP_Created_FullName { get; set; }
        public string Income_Date_Text { get; set; }
        public string End_Date_Text { get; set; }
        public string IVP_Momayez_FullName { get; set; }

    }

    public class TM_Income_Visit_Parts_ViewModel_pagging
    {
        public List<TM_Income_Visit_Parts_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Knowladge_Expactation_Managment_ViewModel
    {
        [Key]
        public int KEM_Id { get; set; }
        public int KEM_Part_ID_FK { get; set; }
        public String Part_Name { get; set; }
        public String KEM_Difficulty { get; set; }
        public String KEM_Solution { get; set; }
        public DateTime? KEM_CreateDate { get; set; }
        public String KEM_Create_User_Id_FK { get; set; }
        public String User_FullName { get; set; }
        public bool KEM_IsDeleted { get; set; }
    }
    public class TM_Knowladge_Expactation_Managment_pagging
    {
        public List<TM_Knowladge_Expactation_Managment_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_InsuranceCompanies_ViewModel
    {
        [Key]
        public int IC_Id { get; set; }
        public String IC_CompanyName { get; set; }
        public String IC_Create_User_Id_FK { get; set; }
        public DateTime? IC_CreateDate { get; set; }
        public String User_FullName { get; set; }
        public bool IC_IsDeleted { get; set; }

    }
    public class TM_InsuranceCompanies_pagging
    {
        public List<TM_InsuranceCompanies_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_CarInsurances_ViewModel
    {
        [Key]
        public int CI_Id { get; set; }
        public int CI_Car_Id_FK { get; set; }
        public string Car_Name { get; set; }
        public string Car_Plaque { get; set; }
        public string Car_Color { get; set; }
        public string Car_Chassis_Number { get; set; }
        public int CI_IC_Id_FK { get; set; }
        public string IC_CompanyName { get; set; }
        public int CI_Model_ID_FK { get; set; }
        public string Model_Name { get; set; }
        public int CI_Insurance_Type { get; set; }
        public DateTime? CI_StartDate { get; set; }
        public string CI_StartDate_Text { get; set; }
        public DateTime? CI_EndDate { get; set; }
        public string CI_EndDate_Text { get; set; }
        public DateTime? CI_CreateDate { get; set; }
        public String CI_Create_User_Id_FK { get; set; }
        public string User_FullName { get; set; }
        public String CI_Description { get; set; }
        public bool CI_IsDeleted { get; set; }
        public int? RemainingDays { get; set; }
        public bool IsExpireSoon { get; set; }
    }
    public class TM_CarInsurances_pagging
    {
        public List<TM_CarInsurances_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Adver_WebSite_ViewModel
    {
        [Key]
        public int RT_Id { get; set; }
        public DateTime RT_Create_Date { get; set; }
        public string RT_Create_User_Id { get; set; }
        public string RT_Name { get; set; }
        public string RT_Subject { get; set; }
        public string RT_Body { get; set; }
        public string RT_Description { get; set; }
        public int RT_Status { get; set; }
        public int RT_Type { get; set; }
        public DateTime? RT_Date1 { get; set; }
        public string RT_Date1_Text { get; set; }
        public DateTime? RT_Date2 { get; set; }
        public string RT_Date2_Text { get; set; }
        public string RT_Text1 { get; set; }
        public string RT_Text2 { get; set; }
        public int RT_Select1 { get; set; }
        public int RT_Select2 { get; set; }
        public string RT_Saver_FullName { get; set; }
        public bool RT_IsDeleted { get; set; }

    }
    public class TM_Adver_WebSite_pagging
    {
        public List<TM_Adver_WebSite_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Adver_Conference_ViewModel
    {
        [Key]
        public int RT_Id { get; set; }
        public DateTime RT_Create_Date { get; set; }
        public string RT_Create_User_Id { get; set; }
        public string RT_Name { get; set; }
        public string RT_Subject { get; set; }
        public string RT_Body { get; set; }
        public string RT_Description { get; set; }
        public int RT_Status { get; set; }
        public int RT_Type { get; set; }
        public DateTime? RT_Date1 { get; set; }
        public string RT_Date1_Text { get; set; }
        public DateTime? RT_Date2 { get; set; }
        public string RT_Date2_Text { get; set; }
        public string RT_Text1 { get; set; }
        public string RT_Text2 { get; set; }
        public int RT_Select1 { get; set; }
        public int RT_Select2 { get; set; }
        public string RT_Saver_FullName { get; set; }
        public bool RT_IsDeleted { get; set; }


    }
    public class TM_Adver_Conference_pagging
    {
        public List<TM_Adver_Conference_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Educations_Courses_pagging
    {
        public List<TM_Educations_Courses_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }


    public class TM_Adver_Website_Content_ViewModel_pagging
    {
        public List<TM_Adver_Website_Content_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_WebSite_Task_ViewModel_pagging
    {
        public List<TM_WebSite_Task_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Personnel_Research_ViewModel_Query
    {
        [Key]
        public int PR_Id { get; set; }
        public string PR_Personnel_Id_Fk { get; set; }
        public string PR_Company_Name { get; set; }
        public string PR_Describer_Name { get; set; }
        public string PR_Describer_Position { get; set; }
        public string PR_Phone_Number { get; set; }
        public string PR_Mobile_Number { get; set; }
        public string PR_Describer_Opinion { get; set; }
        public string PR_Description { get; set; }
        public DateTime? PR_End_Research_Date { get; set; }
        public string PR_Answer_1 { get; set; }
        public string PR_Answer_2 { get; set; }
        public string PR_Answer_3 { get; set; }
        public string PR_Answer_4 { get; set; }
        public string PR_Answer_5 { get; set; }
        public int PR_Answer_6 { get; set; }
        public string PR_Answer_7 { get; set; }
        public int PR_Status { get; set; }
        public string PR_CreatedBy_FK { get; set; }
        public DateTime? PR_Created_Date { get; set; }
        public bool PR_IsDeleted { get; set; }
        public string PR_Personnel_FullName { get; set; }
        public string PR_Created_FullName { get; set; }

    }


    public class TM_Personnel_Research_ViewModel
    {
        [Key]
        public int PR_Id { get; set; }
        public string PR_Personnel_Id_Fk { get; set; }
        public string PR_Company_Name { get; set; }
        public string PR_Describer_Name { get; set; }
        public string PR_Describer_Position { get; set; }
        public string PR_Phone_Number { get; set; }
        public string PR_Mobile_Number { get; set; }
        public string PR_Describer_Opinion { get; set; }
        public string PR_Description { get; set; }
        public DateTime? PR_End_Research_Date { get; set; }
        public string PR_Answer_1 { get; set; }
        public string PR_Answer_2 { get; set; }
        public string PR_Answer_3 { get; set; }
        public string PR_Answer_4 { get; set; }
        public string PR_Answer_5 { get; set; }
        public int PR_Answer_6 { get; set; }
        public string PR_Answer_7 { get; set; }
        public int PR_Status { get; set; }
        public string PR_CreatedBy_FK { get; set; }
        public DateTime? PR_Created_Date { get; set; }
        public bool PR_IsDeleted { get; set; }
        public string PR_Personnel_FullName { get; set; }
        public string PR_Created_FullName { get; set; }
        public string PR_End_Research_Date_Text { get; set; }

    }


    public class TM_Personnel_Research_ViewModel_pagging
    {
        public List<TM_Personnel_Research_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Request_Graphics_ViewModel_pagging
    {
        public List<TM_Request_Graphics_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Bulletin_ViewModel
    {
        [Key]
        public int Bulletin_ID { get; set; }
        public string Bulletin_Code { get; set; }
        public int Bulletin_Type { get; set; }
        public string Bulletin_Subject { get; set; }
        public string Bulletin_Details { get; set; }
        public string Bulletin_Details_HtmlText { get; set; }
        public string Bulletin_Process { get; set; }
        public string Bulletin_Related_Documents { get; set; }
        public string Bulletin_Receivers_Id { get; set; }
        public string Bulletin_Receivers_FullName { get; set; }
        public string Bulletin_Related_Parts_Id { get; set; }
        public string Bulletin_Related_Parts_Name { get; set; }
        public DateTime? Bulletin_SendDate { get; set; }
        public string Bulletin_SendDate_Text { get; set; }
        public string Bulletin_Sender { get; set; }
        public string Bulletin_Sender_Fullname { get; set; }
        public string Bulletin_Sender_Part { get; set; }
        public string Bulletin_Description { get; set; }
        public int Bulletin_Version { get; set; }
        public DateTime? Bulletin_Create_Date { get; set; }
        public string Bulletin_Create_Date_Text { get; set; }
        public string Bulletin_Create_User_Id { get; set; }
        public string Bulletin_Create_User_FullName { get; set; }
        public int Bulletin_Status { get; set; }
        public string Bulletin_Information_Channel_Id { get; set; }
        public string Bulletin_Information_Channel_Text { get; set; }
        public DateTime? Bulletin_Validity_Date { get; set; }
        public string Bulletin_Validity_Date_Text { get; set; }
        public bool Bulletin_IsDeleted { get; set; }
        public bool Bulletin_IsFull { get; set; }
    }
    public class TM_Bulletin_ViewModel_pagging
    {
        public List<TM_Bulletin_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class QuotationRahkaran_Query_pagging
    {
        public List<QuotationRahkaran_Query> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Think_Room_ViewModel
    {
        [Key]
        public int TR_Id { get; set; }
        public string TR_Subject { get; set; }
        public string TR_Participants_Id_Fk { get; set; }
        public string TR_Participants_FullName { get; set; }
        public string TR_Description { get; set; }
        public string TR_Result { get; set; }
        public int TR_Status { get; set; }
        public string TR_CreatedBy_FK { get; set; }
        public DateTime? TR_Created_Date { get; set; }
        public bool TR_IsDeleted { get; set; }
        public string TR_Created_FullName { get; set; }
    }


    public class TM_Think_Room_ViewModel_pagging
    {
        public List<TM_Think_Room_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Technical_Specifications_Parts_ViewModel
    {
        [Key]
        public int TSP_Id { get; set; }
        public string TSP_Part_Name { get; set; }
        public string TSP_Part_Code { get; set; }
        public string TSP_Usage { get; set; }
        public string TSP_Description { get; set; }
        public int TSP_Status { get; set; }
        public string TSP_CreatedBy_FK { get; set; }
        public DateTime? TSP_Created_Date { get; set; }
        public bool TSP_IsDeleted { get; set; }
        public string TSP_Created_FullName { get; set; }
    }

    public class TM_Technical_Specifications_Parts_ViewModel_pagging
    {
        public List<TM_Technical_Specifications_Parts_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Jobs_ViewModel
    {
        [Key]
        public int Job_ID { get; set; }
        public string Job_Title { get; set; }
        public string Job_Description { get; set; }
        public string Job_CreatedBy_Fk { get; set; }
        public DateTime? Job_Created_Date { get; set; }
        public bool Job_IsDeleted { get; set; }
        public string Job_Created_FullName { get; set; }
    }

    public class TM_Jobs_ViewModel_pagging
    {
        public List<TM_Jobs_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    public class TM_Relations_ViewModel
    {
        [Key]
        public int RelationID { get; set; }
        public string Relation { get; set; }
        public string Relation_Description { get; set; }
        public string Relation_CreatedBy_Fk { get; set; }
        public DateTime? Relation_Created_Date { get; set; }
        public bool Relation_IsDeleted { get; set; }
        public string Relation_Created_FullName { get; set; }
    }


    public class TM_Relations_ViewModel_pagging
    {
        public List<TM_Relations_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    public class TM_My_Family_ViewModel_Query
    {
        [Key]
        public int MF_Id { get; set; }
        public string MF_Personnel_Id_Fk { get; set; }
        public int MF_Relation_Id_Fk { get; set; }
        public int MF_Job_Id_Fk { get; set; }
        public DateTime? MF_Birth_Date { get; set; }
        public string MF_Tell { get; set; }
        public string MF_Description { get; set; }
        public string MF_CreatedBy_FK { get; set; }
        public DateTime? MF_Created_Date { get; set; }
        public bool MF_IsDeleted { get; set; }
        public string MF_Relation { get; set; }
        public string MF_Job { get; set; }
        public string MF_Personnel_FullName { get; set; }
        public string MF_Created_FullName { get; set; }
    }

    public class TM_My_Family_ViewModel
    {
        [Key]
        public int MF_Id { get; set; }
        public string MF_Personnel_Id_Fk { get; set; }
        public int MF_Relation_Id_Fk { get; set; }
        public int MF_Job_Id_Fk { get; set; }
        public DateTime? MF_Birth_Date { get; set; }
        public string MF_Tell { get; set; }
        public string MF_Description { get; set; }
        public string MF_CreatedBy_FK { get; set; }
        public DateTime? MF_Created_Date { get; set; }
        public bool MF_IsDeleted { get; set; }
        public string MF_Relation { get; set; }
        public string MF_Job { get; set; }
        public string MF_Personnel_FullName { get; set; }
        public string MF_Created_FullName { get; set; }
        public string MF_Birth_Date_Text { get; set; }
    }


    public class TM_My_Family_ViewModel_pagging
    {
        public List<TM_My_Family_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Party_Main_ViewModlLawyers
    {
        [Key]
        public int Prt_Id { get; set; }

        public int Prt_Type { get; set; }
        public int Prt_Gender { get; set; }
        public string Prt_First_Name { get; set; }
        public string Prt_Last_Name { get; set; }
        public string Prt_Company_NationalID { get; set; }
        public string Prt_Mobile_Tel { get; set; }
        public string Prt_Main_Tel { get; set; }
        public int Prt_State_Id_Fk { get; set; }
        public string Prt_Address { get; set; }
        public int Prt_City_Id_Fk { get; set; }
        public int Prt_Area_Id_Fk { get; set; }
        public string State_Name { get; set; }
        public string Prt_Creator_User_Id_Fk { get; set; }
        public string User_FullName { get; set; }
        public DateTime Prt_Create_Date { get; set; }
        public bool? Prt_IsDeleted { get; set; }
        public int? FileCount { get; set; }
    }
    public class TM_Party_Main_ViewModlLawyers_pagging
    {
        public List<TM_Party_Main_ViewModlLawyers> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class Moving_Roles_ViewModel_pagging
    {
        public List<TM_Moving_Roles_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class Account_Infos_ViewModel_pagging
    {
        public List<TM_Account_Infos_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    //Account Infos
    public class TM_Account_Infos_ViewModel
    {
        public int AI_ID { get; set; }

        public string AI_UserFullName { get; set; }

        public string AI_UserId { get; set; }

        [Required(ErrorMessage = "شماره حساب الزامی است")]
        public string AI_AccountNumber { get; set; }

        [Required(ErrorMessage = "شماره شبا الزامی است")]
        public string AI_ShabaNumber { get; set; }

        [Required(ErrorMessage = "شماره کارت الزامی است")]
        public string AI_CardNumber { get; set; }

        [Required(ErrorMessage = "نام بانک الزامی است")]
        public string AI_BankName { get; set; }

        public string AI_RegistererId { get; set; }
        public string AI_RegistererName { get; set; }

        public DateTime AI_RegisterDate { get; set; }
        //[NotMapped]
        //public string AI_RegisterShamsiDate { get; set; }

        public bool AI_Is_Deleted { get; set; }
        public int? AI_Type { get; set; }
    }
    //Report Chain
    public class TM_ReportChainViewModel
    {
        public int RC_Id { get; set; }

        [Required(ErrorMessage = "نام گزارش الزامی است")]
        public string RC_ReportName { get; set; }

        [Required(ErrorMessage = "نام واحد گزارش دهنده الزامی است")]
        public string RC_ReporterUnit { get; set; }

        [Required(ErrorMessage = "نام واحد یا واحدهای گیرنده الزامی است")]
        public string RC_ReportRecieverUnit { get; set; }

        [Required(ErrorMessage = "نحوه گزارش دهی الزامی است")]
        public string RC_ReportMethod { get; set; }

        public string RC_Description { get; set; }

        [Required(ErrorMessage = "گزارش دهی خودکار الزامی است")]
        public int RC_DafaultReporting { get; set; }
        [NotMapped]
        public string RC_DafaultReportingName { get; set; }

        public string RC_UserId { get; set; }
        public string RC_RegistererName { get; set; }

        public DateTime RC_RegisterDate { get; set; }

        public bool RC_IsDeleted { get; set; }
    }
    public class TM_ReportChainViewModel_pagging
    {
        public List<TM_ReportChainViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Request_Graphics1_ViewModel_pagging
    {
        public List<TM_Request_Graphics_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_OrganizationAnnouncements_ViewModel_pagging
    {
        public List<TM_OrganizationAnnouncements_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    //Organization Announcements
    public class TM_OrganizationAnnouncements_ViewModel
    {
        public int OA_Id { get; set; }
        [Required(ErrorMessage = "موضوع اجباری است")]
        public string OA_Subject { get; set; }
        [Required(ErrorMessage = "هدف اجباری است")]
        public string OA_Purpose { get; set; }
        public DateTime? OA_ReleaseDate { get; set; }
        public string OA_ReleaseDate_Text { get; set; }
        public string OA_Description { get; set; }
        public bool OA_Type { get; set; }
        public string OA_RegistererId { get; set; }
        public string OA_RegistererName { get; set; }
        public bool OA_IsDeleted { get; set; }
        public DateTime OA_RegisterDate { get; set; }

    }
    //Request for gifts
    public class TM_Request_For_Gifts_ViewModel_pagging
    {
        public List<TM_Request_For_Gifts_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Brochure_ViewModel
    {
        public int RT_Id { get; set; }
        public DateTime RT_Create_Date { get; set; }
        public string RT_Create_Date_Text { get; set; }
        public string RT_Create_User_Id { get; set; }
        public string RT_Name { get; set; }
        public string RT_Subject { get; set; }
        public string RT_Body { get; set; }
        public string RT_Description { get; set; }
        public int RT_Status { get; set; }
        public int RT_Type { get; set; }
        public DateTime? RT_Date1 { get; set; }
        public string RT_Date1_Text { get; set; }
        public DateTime? RT_Date2 { get; set; }
        public string RT_Date2_Text { get; set; }
        public string RT_Text1 { get; set; }
        public string RT_Text2 { get; set; }
        public int RT_Select1 { get; set; }
        public int RT_Select2 { get; set; }
        public string RT_Saver_FullName { get; set; }
        public bool IsDeleted { get; set; }
    }
    public class TM_Catalog_ViewModel
    {
        [Key]
        public int RT_Id { get; set; }
        public DateTime RT_Create_Date { get; set; }
        public string RT_Create_Date_Text { get; set; }
        public string RT_Create_User_Id { get; set; }
        public string RT_Name { get; set; }
        public string RT_Subject { get; set; }
        public string RT_Body { get; set; }
        public string RT_Description { get; set; }
        public int RT_Status { get; set; }
        public int RT_Type { get; set; }
        public DateTime? RT_Date1 { get; set; }
        public string RT_Date1_Text { get; set; }
        public DateTime? RT_Date2 { get; set; }
        public string RT_Date2_Text { get; set; }
        public string RT_Text1 { get; set; }
        public string RT_Text2 { get; set; }
        public int RT_Select1 { get; set; }
        public int RT_Select2 { get; set; }
        public string RT_Saver_FullName { get; set; }
        public bool IsDeleted { get; set; }
    }

    public class TM_Newspaper_ViewModel
    {
        public int RT_Id { get; set; }
        public DateTime RT_Create_Date { get; set; }
        public string RT_Create_Date_Text { get; set; }
        public string RT_Create_User_Id { get; set; }
        public string RT_Name { get; set; }
        public string RT_Subject { get; set; }
        public string RT_Body { get; set; }
        public string RT_Description { get; set; }
        public int RT_Status { get; set; }
        public int RT_Type { get; set; }
        public DateTime? RT_Date1 { get; set; }
        public string RT_Date1_Text { get; set; }
        public DateTime? RT_Date2 { get; set; }
        public string RT_Date2_Text { get; set; }
        public string RT_Text1 { get; set; }
        public string RT_Text2 { get; set; }
        public int RT_Select1 { get; set; }
        public int RT_Select2 { get; set; }
        public string RT_Saver_FullName { get; set; }
        public bool RT_IsDeleted { get; set; }

    }

    public class TM_Magazine_ViewModel
    {
        public int RT_Id { get; set; }
        public DateTime RT_Create_Date { get; set; }
        public string RT_Create_Date_Text { get; set; }
        public string RT_Create_User_Id { get; set; }
        public string RT_Name { get; set; }
        public string RT_Subject { get; set; }
        public string RT_Body { get; set; }
        public string RT_Description { get; set; }
        public int RT_Status { get; set; }
        public int RT_Type { get; set; }
        public DateTime? RT_Date1 { get; set; }
        public string RT_Date1_Text { get; set; }
        public DateTime? RT_Date2 { get; set; }
        public string RT_Date2_Text { get; set; }
        public string RT_Text1 { get; set; }
        public string RT_Text2 { get; set; }
        public int RT_Select1 { get; set; }
        public int RT_Select2 { get; set; }
        public string RT_Saver_FullName { get; set; }
        public bool RT_IsDeleted { get; set; }

    }
    public class TM_Brochure_ViewModel_pagging
    {
        public List<TM_Brochure_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Catalog_ViewModel_pagging
    {
        public List<TM_Catalog_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    public class TM_Newspaper_ViewModel_pagging
    {
        public List<TM_Newspaper_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    public class TM_Magazine_ViewModel_pagging
    {
        public List<TM_Magazine_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Bulletin_Attachments_List_Query_ViewModel

    {
        public List<TM_Bulletin_Attachments_Query> TM_Bulletin_Attachments_List_Query_All { get; set; }

    }
    public class TM_Request_Advice_ViewModel_pagging
    {
        public List<TM_Request_Advice_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    public class ChatMessageViewModel
    {
        public long SenderUserId { get; set; }
        public string SenderUserName { get; set; }

        public long ReceiverUserId { get; set; }
        public string ReceiverUserName { get; set; }

        public string Message { get; set; }
        public string PersianDate { get; set; }
        public DateTime? RawDate { get; set; }
    }
    public class TM_All_State_History_ViewModel
    {
        [Key]
        public int ASH_Id { get; set; }
        public DateTime ASH_CreateDate { get; set; }
        public string ASH_Creator_User_Id_Fk { get; set; }
        public string ASH_Creator_User_FullName { get; set; }
        public int ASH_Form_Id_FK { get; set; }
        public int ASH_Record_Id_FK { get; set; }
        public int ASH_FromStatus { get; set; }
        public int ASH_ToStatus { get; set; }
        public int ASH_Last_TypeStatus { get; set; }
        public int ASH_Last_Status { get; set; }
    }
    public class TM_All_Calls_ViewModel3
    {
        [Key]
        public int ACal_Id { get; set; }
        public DateTime ACal_Date { get; set; }
        public string ACal_User_Id_Fk { get; set; }
        public string ACal_Subject { get; set; }
        public int ACal_Status { get; set; }
        public int ACal_Type { get; set; }
        public DateTime? ACal_Do_Date { get; set; }
        public string ACal_Do_Date_Text { get; set; }
        public string ACal_Related_Table_Name { get; set; }
        public int? ACal_Form_Code { get; set; }
        public int? ACal_Related_Id_Fk { get; set; }
        public int? ACal_Duration { get; set; }
        public int ACal_Sms_Reminder { get; set; }
        public DateTime? ACal_Reminder_Time { get; set; }
        public string ACal_Reminder_Time_Text { get; set; }
        public string ACal_Desc { get; set; }
        public string ACal_Opposite_Party { get; set; }
        public string Mov_User_First_Name { get; set; }
        public string Mov_User_Last_Name { get; set; }
        public string extra_details { get; set; }
    }
    public class TM_WastageTypes_ViewModel
    {
        [Key]
        public int WSTT_Id { get; set; }
        public String WSTT_Title { get; set; }
        public DateTime? WSTT_CreateDate { get; set; }
        public string WSTT_Create_User_Id_FK { get; set; }
        public string User_FullName { get; set; }
        public bool WSTT_IsDeleted { get; set; }
    }
    public class TM_WastageTypes_ViewModel_pagging
    {
        public List<TM_WastageTypes_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Wastages_ViewModel
    {
        [Key]
        public int WST_Id { get; set; }
        public string WST_Subject { get; set; }
        public int WST_WastageTypes_Id_FK { get; set; }
        public string WastageTitle { get; set; }
        public int WST_Part_ID_FK { get; set; }
        public string Part_Name { get; set; }
        public string WST_Description { get; set; }
        public int WST_Status { get; set; }
        public DateTime? WST_CreateDate { get; set; }
        public string WST_Create_User_Id_FK { get; set; }
        public string User_FullName { get; set; }
        public bool WST_IsDeleted { get; set; }
    }
    public class TM_Wastages_ViewModel_pagging
    {
        public List<TM_Wastages_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Media_Types_ViewModel
    {
        [Key]
        public int MT_Id { get; set; }
        public int MT_Type { get; set; }
        public string MT_FileFormat { get; set; }
        public string MT_Create_User_Id_FK { get; set; }
        public string User_FullName { get; set; }
        public DateTime? MT_CreateDate { get; set; }
        public bool MT_IsDeleted { get; set; }

    }
    public class TM_Media_Types_ViewModel_pagging
    {
        public List<TM_Media_Types_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Discount_Requests_ViewModel
    {
        [Key]
        public int DR_Id { get; set; }
        public string DR_Customer_Name { get; set; }
        public string DR_Proforma_Number { get; set; }
        public decimal? DR_Current_Price { get; set; }
        public decimal? DR_Customer_Req_Price { get; set; }
        public decimal? DR_Agreed_Price { get; set; }
        public decimal? DR_Purchase_Price { get; set; }
        public decimal? DR_Price_Difference { get; set; }
        public int DR_Status { get; set; }
        public DateTime? DR_Created_Date { get; set; }
        public string DR_Created_By { get; set; }
        public bool DR_Is_Deleted { get; set; }
        public string DR_Created_FullName { get; set; }
    }

    public class TM_Discount_Requests_ViewModel_pagging
    {
        public List<TM_Discount_Requests_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_FamilyRelationship_Frienship_ViewModel
    {
        [Key]
        public int FRF_Id { get; set; }
        public string FRF_Personnel_Id { get; set; }
        public string FRF_OtherPersonnel_Id { get; set; }
        public int FRF_Relation_ID_Fk { get; set; }
        public string FRF_Description { get; set; }
        public int FRF_Status { get; set; }
        public bool FRF_IsDeleted { get; set; }
        public DateTime? FRF_CreatedDate { get; set; }
        public string FRF_CreatedBy { get; set; }
        public string FRF_Relation { get; set; }
        public string FRF_Personnel_FullName { get; set; }
        public string FRF_Other_Personnel_FullName { get; set; }
        public string FRF_Created_FullName { get; set; }

    }

    public class TM_FamilyRelationship_Frienship_ViewModel_pagging
    {
        public List<TM_FamilyRelationship_Frienship_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_HR_Safty_ViewModel_pagging
    {
        public List<TM_HR_Safty_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class Personnel_Non_Requirement_viewModel
    {
        [Key]
        public int PNR_Id { get; set; }
        public string PNR_RequiestUserId_FK { get; set; }
        public string PNR_RequiestUserName { get; set; }
        public DateTime? PNR_RequiestDate { get; set; }
        public string PNR_RequiestDate_Text { get; set; }
        public string PNR_PersonnelId_FK { get; set; }
        public string PNR_PersonnelName { get; set; }
        public string PNR_ManagerName { get; set; }
        public string PNR_PersonnelCode { get; set; }
        public string PNR_Side { get; set; }
        public string PNR_Unit { get; set; }
        public string PNR_WorkHistory { get; set; }
        public string PNR_RequiestReason { get; set; }
        public string PNR_RequiestComment { get; set; }
        public string PNR_ManagerComment { get; set; }
        public string PNR_HRComment { get; set; }
        public string PNR_CeoComment { get; set; }
        public string PNR_CreateUserId_FK { get; set; }
        public string PNR_CreateUserName { get; set; }
        public DateTime? PNR_CreateDate { get; set; }
        public DateTime? PNR_ExitDate { get; set; }
        public string PNR_ExitDate_Text { get; set; }
        public int PNR_Status { get; set; }
        public bool PNR_Is_Deleted { get; set; }
    }

    public class Personnel_Non_Requirement_PagingViewModel
    {
        public List<Personnel_Non_Requirement_viewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Broker_Customer_Assignment_ViewModel
    {
        [Key]
        public int BCA_Id { get; set; }
        public int BCA_Broker_Id_Fk { get; set; }
        public string BCA_Broker_FullName { get; set; }
        public long BCA_Customer_Id_Fk { get; set; }
        public string BCA_Customer_FullName { get; set; }
        public long BCA_Customer_PartyId_Fk { get; set; }
        public long BCA_Branch_Id_Fk { get; set; }
        public string BCA_Branch_Title { get; set; }
        public bool BCA_IsActivity { get; set; }
        public DateTime? BCA_CreateDate { get; set; }
        public string BCA_Creator_User_Id_Fk { get; set; }
        public string BCA_Creator_User_FullName { get; set; }
        public bool BCA_IsDeleted { get; set; }
    }
    public class Broker_Customer_Assignment_PagingViewModel
    {
        public List<TM_Broker_Customer_Assignment_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class E_JobApplicantViewModel_pagging
    {
        public List<E_JobApplicantViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Product_Visual_Inspection_Methods_ViewModel
    {
        [Key]
        public int PVIM_Id { get; set; }
        public int PVIM_Subject { get; set; }
        public string PVIM_Similarities { get; set; }
        public string PVIM_Differences { get; set; }
        public string PVIM_Description { get; set; }
        public string PVIM_CreatedBy_FK { get; set; }
        public DateTime? PVIM_Created_Date { get; set; }
        public bool PVIM_IsDeleted { get; set; }
        public string PVIM_Created_FullName { get; set; }
        public string PVIM_Topic { get; set; }
    }

    public class TM_Product_Visual_Inspection_Methods_ViewModel_pagging
    {
        public List<TM_Product_Visual_Inspection_Methods_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }


    public class TM_Product_Visual_Inspection_Methods_Attachments_List_Query_ViewModel

    {
        public List<TM_Product_Visual_Inspection_Methods_Attachments_Query> TM_Product_Visual_Inspection_Methods_Attachments_List_Query_All { get; set; }

    }


    public class TM_Product_Visual_Inspection_Topics_ViewModel

    {
        [Key]
        public int PVIT_Id { get; set; }
        public string PVIT_Topic { get; set; }
        public string PVIT_Description { get; set; }
        public string PVIT_CreatedBy_FK { get; set; }
        public DateTime? PVIT_Created_Date { get; set; }
        public bool PVIT_IsDeleted { get; set; }
        public string PVIT_Created_FullName { get; set; }
    }


    public class TM_Product_Visual_Inspection_Topics_ViewModel_pagging
    {
        public List<TM_Product_Visual_Inspection_Topics_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Educations_Books_LoanRequest_ViewModel_pagging
    {
        public List<TM_Educations_Books_LoanRequest_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Technicians_ViewModel
    {
        public int TNS_Id { get; set; }
        public string TNS_FirstName { get; set; }
        public string TNS_LastName { get; set; }
        public string TNS_Telephone { get; set; }
        public string TNS_WorkContext { get; set; }
        public string TNS_Skills { get; set; }
        public string TNS_SkillsName { get; set; }
        public int TNS_Status { get; set; }
        public bool TNS_IsDeleted { get; set; }
        public string TNS_RegistererId { get; set; }
        public string TNS_RegistererFullName { get; set; }
        public DateTime TNS_CreateDate { get; set; }
    }
    public class TM_Technicians_ViewModel_pagging
    {
        public List<TM_Technicians_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class E_Skills_ViewModel
    {
        public int Sk_Id { get; set; }
        public string Sk_Title { get; set; }
        public int Sk_Order { get; set; }

    }
    public class E_Skills_ViewModel_pagging
    {
        public List<E_Skills_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Tel_QC_ViewModel_pagging
    {
        public List<TM_Tel_QC_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Job_Advertisement_ViewModel_pagging
    {
        public List<TM_Job_Advertisement_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class Rah_Branch_ViewModel
    {
        public long BranchID { get; set; }
        public string Title { get; set; }
    }
    public class PersonelInfo_ViewModel
    {
        public string code { get; set; }
        public string Part_Name { get; set; }
        public string Job_Full_Name { get; set; }
    }
    public class TM_Request_Credit_Celling_ViewModel_pagging
    {
        public List<TM_Request_Credit_Celling_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Load_Channels_ViewModel
    {
        [Key]
        public int TLC_Id { get; set; }
        public string TLC_Title { get; set; }
        public String TLC_Create_User_Id_FK { get; set; }
        public string User_FullName { get; set; }
        public DateTime? TLC_CreateDate { get; set; }
        public bool TLC_IsDeleted { get; set; }

    }
    public class TM_Load_Channels_ViewModel_pagging
    {
        public List<TM_Load_Channels_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    public class TM_Media_Requests_ViewModel
    {
        [Key]
        public int MR_Id { get; set; }
        [NotMapped]
        public List<int> MR_LoadChannelsId_FK_list { get; set; }
        public string MR_LoadChannelsId_FK { get; set; }
        public string MR_LoadChannels_Text { get; set; }
        public int MR_MediaTypesId_FK { get; set; }
        public int Type { get; set; }
        public string FileFormat { get; set; }
        public string MR_Subject { get; set; }
        public int MR_Orientation { get; set; }
        public string MR_MaxSize { get; set; }
        public string MR_Image_Resolution { get; set; }
        public int? MR_Audio_DurationSec { get; set; }
        public string MR_AspectRatio { get; set; }
        public int? MR_Count { get; set; }
        public string MR_Create_User_Id_FK { get; set; }
        public string User_FullName { get; set; }
        public DateTime MR_CreateDate { get; set; }
        public bool MR_IsDeleted { get; set; }
        public int MR_Status { get; set; }
        public DateTime? MR_Date_Delivery { get; set; }
        public string MR_Date_Delivery_text { get; set; }
        public string MR_Worker_User_Id_FK { get; set; }
        [NotMapped]
        public List<string> MR_Worker_User_Id_FK_list { get; set; }
        public string MR_Worker_Name { get; set; }
        public string MR_Senario { get; set; }
        public string MR_Parts { get; set; }
        public DateTime? MR_Needed_Date { get; set; }
        public string MR_Needed_Date_text { get; set; }
        public int? MR_Number_Day_Delivery { get; set; }
        public string MR_Result_Review { get; set; }
        public string MR_Meaning { get; set; }
        public string MR_Score { get; set; }
        public string MR_Opinion { get; set; }
        public string MR_Opinion_Moral { get; set; }
        public string MR_Desc { get; set; }

    }
    public class TM_Media_Requests_ViewModel_pagging
    {
        public List<TM_Media_Requests_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Media_Requests_Attachments_List_Query_ViewModel

    {
        public List<TM_Media_Requests_Attachments_Query> TM_Media_Requests_Attachments_List_Query_All { get; set; }

    }
    //AfterSale_Issues
    public class TM_AfterSale_Issues_ViewModel
    {
        public int AS_Issue_Id { get; set; }
        [Required(ErrorMessage = "نام عیب الزامی است")]
        public string AS_Issue_Name { get; set; }
        public string AS_Isuue_Description { get; set; }
        public int? AS_Issue_Parent_Id { get; set; }
        public string AS_Issue_Parent_Name { get; set; }
        public string AS_Issue_Saver_Id { get; set; }
        public string AS_Issue_Saver_Name { get; set; }
        public DateTime? AS_Issue_Create_Date { get; set; }
        public bool AS_Is_Deleted { get; set; }
    }
    public class TM_AfterSale_Issues_ViewModel_pagging
    {
        public List<TM_AfterSale_Issues_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Bussiness_Model_All_ViewModel_pagging
    {
        public List<TM_Bussiness_Model_All_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Protest_ViewModel_pagging
    {
        public List<TM_Protest_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_IssueTypes_ViewModel
    {
        [Key]
        public int IT_IssueTypeId { get; set; }
        public string IT_Title { get; set; }
        public string IT_Create_User_Id_FK { get; set; }
        public DateTime? IT_CreateDate { get; set; }
        public string User_FullName { get; set; }
        public bool IT_IsDeleted { get; set; }
    }
    public class TM_IssueTypes_ViewModel_pagging
    {
        public List<TM_IssueTypes_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }




    public class TM_Protest_Issues_ViewModel
    {
        [Key]
        public int PI_Id { get; set; }
        public int PI_Protested_Id_FK { get; set; }
        public string PI_IssueTypeId_FK { get; set; }
        public string Pro_Customer_FullName { get; set; }
        public string PI_IssueTypeText { get; set; }
        public string PI_Title { get; set; }
        public string PI_Description { get; set; }
        public string PI_AdditionalNotes { get; set; }
        public string PI_CorectiveActions { get; set; }
        public int PI_Status { get; set; }
        public string PI_ReasonId_FK { get; set; }
        public string PI_ReasonText { get; set; }
        public DateTime? PI_CreateDate { get; set; }
        public DateTime? PI_ReviewDate { get; set; }
        public string PI_ReviewDate_Text { get; set; }
        public string PI_ReviewComment { get; set; }
        public string PI_Create_User_Id_FK { get; set; }
        public string PI_Create_User_FullName { get; set; }
        public int PI_Create_Part_Id_FK { get; set; }
        public string PI_Create_Part_Name { get; set; }
        public bool PI_IsDeleted { get; set; }
        public string Orders { get; set; }
        public string Units { get; set; }
    }
    public class TM_Protest_Issues_ViewModel_pagging
    {
        public List<TM_Protest_Issues_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Protest_Issues_Stakeholder_ViewModel
    {
        [Key]
        public int PISH_Id { get; set; }
        public int PISH_PI_Id_FK { get; set; }
        public int PISH_Part_Id_FK { get; set; }
        public string Part_NameStakeholder { get; set; }
        public string PISH_User_Id_FK { get; set; }
        public string UserStakeholder_Name { get; set; }
        public string PISH_Description { get; set; }
        public string PISH_Create_User_Id_FK { get; set; }
        public string UserStakeholder_FullName { get; set; }
        public DateTime? PISH_CreateDate { get; set; }
        public bool PISH_IsDeleted { get; set; }

    }
    public class TM_Protest_Issues_Stakeholder_ViewModel_pagging
    {
        public List<TM_Protest_Issues_Stakeholder_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class List_Rah_order
    {
        public long OrderID { get; set; }
        public string Number { get; set; }
        public DateTime Date { get; set; }
    }
    public class List_Rah_Purchase
    {
        [Key]
        public string PurchaseNumber { get; set; }
        public string FullName { get; set; }
    }
    public class Protest_Issues_Order_ViewModel
    {
        [Key]
        public string PIO_SalesOrderNumber { get; set; }
        public string PIO_PurchaseOrderNumber { get; set; }
    }

    public class TM_Standards_ViewModel_pagging
    {
        public List<TM_Standards_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }



    public class TM_Standard_Item_ViewModel_pagging
    {
        public List<TM_Standard_Item_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    //Update Standard
    public class TM_Standards_ViewModel
    {
        [Key]
        public int STD_Id { get; set; }
        public int STD_CategoryId_Fk { get; set; }
        public string STD_Title { get; set; }
        public string STD_Version { get; set; }
        public bool STD_IsActive { get; set; }
        public DateTime? STD_Create_Date { get; set; }
        public string STD_Creator_User_Id_Fk { get; set; }
        public string STD_Creator_FullName { get; set; }
        public string STD_CategoryName { get; set; }
        public string STD_Code { get; set; }
        public string STD_Goal { get; set; }
        public string STD_Owner_Id_Fk { get; set; }
        public int STD_Parts_Id_Fk { get; set; }
        public string STD_Owner_FullName { get; set; }
        public string STD_PartName { get; set; }
    }

    public class TM_Standards_ViewModel_Version
    {
        [Key]
        public int STD_Id { get; set; }
        public int STD_CategoryId_Fk { get; set; }
        public string STD_Title { get; set; }
        public string STD_Version { get; set; }
        public bool STD_IsActive { get; set; }
        public DateTime? STD_Create_Date { get; set; }
        public string STD_Creator_User_Id_Fk { get; set; }
        public string STD_Creator_FullName { get; set; }
        public string STD_CategoryName { get; set; }
        public string STD_Code { get; set; }
        public string persons { get; set; }
        public string STD_Goal { get; set; }
        public string STD_Owner_Id_Fk { get; set; }
        public int STD_Parts_Id_Fk { get; set; }
        public string STD_Owner_FullName { get; set; }
        public string STD_PartName { get; set; }
    }

    public class TM_Standard_Item_ViewModel
    {
        [Key]
        public int STI_Id { get; set; }
        public int STI_StandardId_Fk { get; set; }
        public string STI_Title { get; set; }
        public string STI_Description { get; set; }
        public decimal STI_Weight { get; set; }
        public bool STI_IsMandatory { get; set; }
        public int STI_OrderIndex { get; set; }
        public bool STI_IsActive { get; set; }
        public DateTime? STI_Create_Date { get; set; }
        public string STI_Creator_User_Id_Fk { get; set; }
        public string STI_Creator_FullName { get; set; }
        public string STI_StandardTitle { get; set; }
        public int? STI_Previous_Item_Id { get; set; }
        public string STI_Version { get; set; }
    }


    public class TM_Standard_Item_ViewModel_Version
    {
        public int? STI_Id { get; set; }
        public int STI_StandardId_Fk { get; set; }
        public string STI_Title { get; set; }
        public decimal STI_Weight { get; set; }
        public int STI_OrderIndex { get; set; }
        public bool STI_IsMandatory { get; set; }
        public bool STI_IsActive { get; set; }
        public string STI_Description { get; set; }
        public int? STI_Previous_Item_Id { get; set; }
    }


    public class TM_Standard_Task_ViewModel_pagging
    {
        public List<TM_Standard_Task_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Standard_Task_Approval_ViewModel
    {
        [Key]
        public int TAP_Id { get; set; }
        public int TAP_TaskId_Fk { get; set; }
        public string TSK_Title { get; set; }
        public string Developer_FullName { get; set; }
        public string TAP_ApprovedBy_Fk { get; set; }
        public string Approved_FullName { get; set; }
        public DateTime? TAP_ApprovedDate { get; set; }
        public decimal TAP_QualityScore { get; set; }
        public string TAP_Creator_User_Id_Fk { get; set; }
        public string User_FullName { get; set; }
        public DateTime? TAP_Create_Date { get; set; }
        public bool TAP_IsDeleted { get; set; }
    }
    public class TM_Standard_Task_Approval_ViewModel_pagging
    {
        public List<TM_Standard_Task_Approval_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    //Standard Category
    public class TM_Standard_Category_ViewModel
    {
        public int STC_Id { get; set; }
        public string STC_Name { get; set; }
        public bool STC_IsActive { get; set; }
        public DateTime? STC_Create_Date { get; set; }
        public string STC_Creator_User_Id_Fk { get; set; }
        public string STC_Creator_User_FullName { get; set; }
        public int? STC_Parent_Id_Fk { get; set; }
        public int? STC_Level { get; set; }
    }
    public class TM_Standard_Category_pagging
    {
        public List<TM_Standard_Category_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }


    public class TM_Standard_Change_Type_ViewModel
    {
        public int CHT_Id { get; set; }
        public string CHT_Name { get; set; }
        public string CHT_Description { get; set; }
        public DateTime? CHT_Create_Date { get; set; }
        public string CHT_Creator_User_Id_Fk { get; set; }
        public string CHT_Creator_FullName { get; set; }
        public int CSI_StandardItemId_Fk { get; set; }
        public string CSI_StandardItemName { get; set; }
        public int CSI_StandardId_Fk { get; set; }
        public string CSI_StandardName { get; set; }
        public bool CHT_IsDeleted { get; set; }
        public string persons { get; set; }

    }
    public class TM_Standard_Change_Type_StandardItem_ViewModel
    {
        public int CSI_Id { get; set; }
        public int CSI_ChangeTypeId_Fk { get; set; }
        public int CSI_StandardItemId_Fk { get; set; }
        public string StandardItemName { get; set; }
        public int CSI_StandardId_Fk { get; set; }
        public string CSI_StandardName { get; set; }
        public DateTime CSI_Create_Date { get; set; }
        public string CSI_Creator_User_Id_Fk { get; set; }
        public bool CSI_IsDeleted { get; set; }
        public string CSI_Version { get; set; }
    }
    public class TM_Standard_Change_Type_ViewModel_pagging
    {
        public List<TM_Standard_Change_Type_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }



    //Standard_Task_Cheklist
    public class TM_Standard_Task_Checklist_ViewModel
    {
        public int TCL_Id { get; set; }
        public int TCL_TaskId_Fk { get; set; }
        public string TCL_TaskName_Fk { get; set; }
        public int TCL_StandardItemId_Fk { get; set; }
        public string TCL_TitleSnapshot { get; set; }
        public string TCL_DescriptionSnapshot { get; set; }
        public bool TCL_IsChecked { get; set; }
        public string TCL_CheckedBy_Fk { get; set; }
        public string TCL_CheckedByName_Fk { get; set; }
        public DateTime? TCL_CheckedDate { get; set; }
        public string TCL_CheckedDate_Shamsi { get; set; }
        public decimal TCL_Score { get; set; }
        public DateTime? TCL_Create_Date { get; set; }
        public string TCL_Creator_User_Id_Fk { get; set; }
        public string TCL_Creator_User_Name_Fk { get; set; }
        //public string TCL_Scorer_User_Id_Fk { get; set; }
        //public string TCL_Scorer_User_Name { get; set; }
        //public DateTime? TCL_ScoreDate { get; set; }
        public int TCL_Status { get; set; }
        public string TCL_Description { get; set; }
        public int TCL_Flag { get; set; }

        public string persons { get; set; }

    }
    public class ChecklistItemDto
    {
        public int TCL_Id { get; set; }
        public int TCL_StandardItemId_Fk { get; set; }
        public string TCL_TitleSnapshot { get; set; }
        public string TCL_DescriptionSnapshot { get; set; }
        public int? TCL_Status { get; set; }
        public string TCL_Description { get; set; }
    }

    public class TM_Standard_Task_Checklist_ViewModel_pagging
    {
        public List<TM_Standard_Task_Checklist_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    public class QutationCustomerInfo
    {
        public long PartyID { get; set; }
        public int Type { get; set; }
        public int? Gender { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName { get; set; }
        public string CompanyName { get; set; }
        public string NationalID { get; set; }
        public string EconomicCode { get; set; }
        public string Mobile { get; set; }
        public string Tel { get; set; }
        public string salesofficename { get; set; }
        public long? SalesOfficeID { get; set; }
        public long CustomerID { get; set; }
        public string Number { get; set; }
        public string AdditionalNotes { get; set; }
        public string Account { get; set; }
        public long AccountID { get; set; }
    }



    public class QutationCustomerAddressInfo
    {
        public long PartyID { get; set; }
        public string AddressDetails { get; set; }
        public string AddressName { get; set; }
        public string ZipCode { get; set; }
        public string Country_Name { get; set; }
        public string State_Name { get; set; }
        public string City_Name { get; set; }
        public string Area_Name { get; set; }
    }
    public class SalesOffice
    {
        public long SalesOfficeID { get; set; }
        public string Name { get; set; }
    }
    public class RahCity
    {
        public long RegionalDivisionID { get; set; }
        public string Name { get; set; }
    }
    public class AddressInfo
    {
        public bool IsMain { get; set; }
        public string Details { get; set; }
        public string Name { get; set; }
        public string ZipCode { get; set; }
        public int RegionalDivisionRef { get; set; }
        public bool IsInvoice { get; set; }
        public bool IsShipping { get; set; }
        public bool IsDefault { get; set; }
    }
    public class RahCustomerInfo
    {
        public int Prt_Id { get; set; }
        public int Prt_P_C { get; set; }
        public int? Prt_Gender { get; set; }
        public string Prt_First_Name { get; set; }
        public string Prt_Last_Name { get; set; }
        public string Prt_Company_Name { get; set; }
        public string NationalID { get; set; }
        public string EconomicCode { get; set; }
        public string Mobile { get; set; }
        public string Tel { get; set; }
        public int salesofficename { get; set; }
        public string address { get; set; }
    }

    //public class RegisterPartRequest
    //{
    //    public long? CategoryRef { get; set; }
    //    public int? PartType { get; set; }
    //    public int? ReservationLevel { get; set; }
    //    public bool? ReserveWithTrackingFactor { get; set; }
    //    public int? PartNature { get; set; }
    //    public long? SecondUnitRef { get; set; }

    //    public string PropertiesComment { get; set; }
    //    public string TechnicalSpecification { get; set; }

    //    public string Code { get; set; }
    //    public string Name { get; set; }
    //    public string Name_En { get; set; }

    //    public long? MajorUnitID { get; set; }
    //    public string State { get; set; }
    //    public string Nature { get; set; }

    //    public bool? IsInputDocumentSuspended { get; set; }
    //    public bool? IsOutputDocumentSuspended { get; set; }

    //    public decimal? Length { get; set; }
    //    public decimal? Height { get; set; }
    //    public decimal? Weight { get; set; }
    //    public decimal? Width { get; set; }
    //}

    public class TM_Clue_ViewModel_pagging
    {
        public List<TM_Clue_Query_final> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    //TM_Educations_CourseFile_Request
    //public class TM_Educations_CourseFile_Request_ViewModel
    //{
    //    public int CFR_Id { get; set; }
    //    public string CFR_Crerator_UserId_Fk { get; set; }
    //    public string CFR_Crerator_UserName { get; set; }
    //    public DateTime? CFR_Crerate_Date { get; set; }
    //    public string CFR_File_Ids { get; set; }
    //    public string CFR_File_Names { get; set; }
    //    public string CFR_Unit_Supervisor_Id { get; set; }
    //    public string CFR_Unit_Supervisor_Name { get; set; }
    //    public int CFR_Storage { get; set; }
    //    public bool CFR_IsDeleted { get; set; }
    //    public int CFR_Status { get; set; }
    //    public string CFR_Description { get; set; }
    //    public string CFR_SystemNumber { get; set; }
    //    public long CFR_Requester_Id_Fk { get; set; }
    //    public string CFR_Requester_Full_Name { get; set; }
    //}
    public class TM_Educations_CourseFile_Request_ViewModel_pagging
    {
        public List<TM_Educations_CourseFile_Request_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class ListParty_ViewModel_pagging
    {
        public List<ListParty> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class ListParty
    {
        [Key]
        public int Prt_Id { get; set; }
        public string Prt_Show_Name { get; set; }
        public string Prt_Show_NationalID { get; set; }
    }
    public class ReviewTasks_ViewModl
    {
        public int? TaskId { get; set; }
        public string Title { get; set; }
        public string Developer { get; set; }
        public decimal FinalScore { get; set; }
    }

    //======================================================================================================



    public class Survey_ViewModel
    {
        [Key]
        public long CustomerId { get; set; }
        public string CustomerCode { get; set; }
        public string CustomerName { get; set; }
        public string Branch { get; set; }
        public string Broker { get; set; }
        public string CustomerStatus { get; set; }
        public decimal TotalInvoiceAmount { get; set; }
    }
    public class Survey_ViewModel_pagging
    {
        public List<Survey_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    //تناوب خرید و نحوه تسویه حساب

    public class TM_Purchase_Frequencies_ViewModel
    {
        [Key]
        public int PF_Id { get; set; }
        public string PF_Title { get; set; }
        public string PF_CreatedBy_FK { get; set; }
        public DateTime? PF_Created_Date { get; set; }
        public bool PF_IsDeleted { get; set; }
        public string PF_CreatedFullName { get; set; }
    }

    public class TM_Purchase_Frequencies_ViewModel_pagging
    {
        public List<TM_Purchase_Frequencies_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }


    public class TM_Payment_Method_ViewModel
    {
        [Key]
        public int PM_Id { get; set; }
        public string PM_Title { get; set; }
        public string PM_CreatedBy_FK { get; set; }
        public DateTime? PM_Created_Date { get; set; }
        public bool PM_IsDeleted { get; set; }
        public string PM_CreatedFullName { get; set; }
    }

    public class TM_Payment_Method_ViewModel_pagging
    {
        public List<TM_Payment_Method_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    //تولید محتوا روابط عمومی
    public class TM_Public_Relations_ContentRequests_ViewModel
    {
        [Key]
        public int PRCR_Id { get; set; }
        public int PRCR_ContentType { get; set; }
        public string PRCR_Title { get; set; }
        public string PRCR_BaseInfo { get; set; }
        public DateTime? PRCR_Target_Date { get; set; }
        public string PRCR_Department_Re { get; set; }
        public int PRCR_Priority { get; set; }
        public int PRCR_Status { get; set; }
        public string PRCR_Description { get; set; }
        public string PRCR_CreatedBy_FK { get; set; }
        public DateTime? PRCR_Created_Date { get; set; }
        public bool PRCR_IsDeleted { get; set; }
        public string PRCR_Created_FullName { get; set; }
        public string PRCR_TargetDate_Text { get; set; }
    }

    public class TM_Public_Relations_ContentRequests_ViewModel_Query
    {
        [Key]
        public int PRCR_Id { get; set; }
        public int PRCR_ContentType { get; set; }
        public string PRCR_Title { get; set; }
        public string PRCR_BaseInfo { get; set; }
        public DateTime? PRCR_Target_Date { get; set; }
        public string PRCR_Department_Re { get; set; }
        public int PRCR_Priority { get; set; }
        public int PRCR_Status { get; set; }
        public string PRCR_Description { get; set; }
        public string PRCR_CreatedBy_FK { get; set; }
        public DateTime? PRCR_Created_Date { get; set; }
        public bool PRCR_IsDeleted { get; set; }
        public string PRCR_Created_FullName { get; set; }
    }

    public class TM_Public_Relations_ContentRequests_ViewModel_pagging
    {
        public List<TM_Public_Relations_ContentRequests_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    public class TM_Public_Relations_ContentRequests_Attachments_List_Query_ViewModel

    {
        public List<TM_Public_Relations_ContentRequests_Attachments_Query> TM_Public_Relations_ContentRequests_Attachments_List_Query_All { get; set; }

    }
    public class TM_Request_For_Transfer_ViewModel_pagging
    {
        public List<TM_Request_For_Transfer_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_HR_Hospitals_ViewModel
    {
        [Key]
        public int Prt_Id { get; set; }
        public int Prt_Type { get; set; }
        public string Prt_Company_Name { get; set; }
        public int? Prt_SubType { get; set; }
        public string Prt_Main_Tel { get; set; }
        public int Prt_State_Id_Fk { get; set; }
        public int Prt_City_Id_Fk { get; set; }
        public int Prt_Area_Id_Fk { get; set; }
        public string Prt_Address { get; set; }
        public string State_Name { get; set; }
        public string City_Name { get; set; }
        public string Area_Name { get; set; }
        public string Prt_Creator_User_Id_Fk { get; set; }
        public string User_FullName { get; set; }
        public DateTime? Prt_Create_Date { get; set; }
        public bool? Prt_IsDeleted { get; set; }

    }
    public class TM_HR_Hospitals_ViewModel_pagging
    {
        public List<TM_HR_Hospitals_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_HR_Clinics_ViewModel
    {
        [Key]
        public int Prt_Id { get; set; }
        public int Prt_Type { get; set; }
        public string Prt_Company_Name { get; set; }
        public string Prt_Main_Tel { get; set; }
        public int Prt_State_Id_Fk { get; set; }
        public int Prt_City_Id_Fk { get; set; }
        public int Prt_Area_Id_Fk { get; set; }
        public string Prt_Address { get; set; }
        public string State_Name { get; set; }
        public string City_Name { get; set; }
        public string Area_Name { get; set; }
        public string Prt_Creator_User_Id_Fk { get; set; }
        public string User_FullName { get; set; }
        public DateTime? Prt_Create_Date { get; set; }
        public bool? Prt_IsDeleted { get; set; }

    }
    public class TM_HR_Clinics_ViewModel_pagging
    {
        public List<TM_HR_Clinics_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_HR_SpecialistTypes_ViewModel
    {
        [Key]
        public int ST_Id { get; set; }
        public string ST_Name { get; set; }
        public string ST_Create_User_Id_FK { get; set; }
        public string User_FullName { get; set; }
        public DateTime? ST_CreateDate { get; set; }
        public bool ST_IsDeleted { get; set; }
    }
    public class TM_HR_SpecialistTypes_ViewModel_pagging
    {
        public List<TM_HR_SpecialistTypes_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_HR_Specialist_Doctors_ViewModel
    {
        [Key]
        public int Prt_Id { get; set; }
        public int Prt_Type { get; set; }
        public string Prt_First_Name { get; set; }
        public string Prt_Last_Name { get; set; }
        public int? Prt_SubType { get; set; }
        public string ST_Name { get; set; }
        public string Prt_Main_Tel { get; set; }
        public int Prt_State_Id_Fk { get; set; }
        public int Prt_City_Id_Fk { get; set; }
        public int Prt_Area_Id_Fk { get; set; }
        public string Prt_Address { get; set; }
        public string State_Name { get; set; }
        public string City_Name { get; set; }
        public string Area_Name { get; set; }
        public string Prt_Creator_User_Id_Fk { get; set; }
        public string User_FullName { get; set; }
        public DateTime? Prt_Create_Date { get; set; }
        public bool? Prt_IsDeleted { get; set; }

    }
    public class TM_HR_Specialist_Doctors_ViewModel_pagging
    {
        public List<TM_HR_Specialist_Doctors_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Protest_Issues_Attachments_List_Query_ViewModel

    {
        public List<TM_Protest_Issues_Attachments_Query> TM_Protest_Issues_Attachments_List_Query_All { get; set; }

    }
    public class Temp_Fast_Qutation_Detail_ViewModel_pagging
    {
        public List<Temp_Fast_Qutation_Detail> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class UnitOfKala
    {
        [Key]
        public long UnitID { get; set; }
        public string Name { get; set; }
    }
    public class CategoryOfKala
    {
        [Key]
        public long CategoryID { get; set; }
        public string Name { get; set; }
    }
    public class RahKalaInfo
    {
        public int FQD_Id { get; set; }
        public string FQD_Product_Code { get; set; }
        public string FQD_Product_Name { get; set; }
        public long FQD_Product_Unit { get; set; }
        public long FQD_Product_Category { get; set; }
        public int FQD_Product_Nature { get; set; }
    }
    public class RahSupplier
    {
        [Key]
        public long SupplierID { get; set; }
        public string FullName { get; set; }
    }
    public class E_EQTestViewModel
    {
        [Key]
        public int EQT_ID { get; set; }
        public decimal EQT_self_expression { get; set; }
        public decimal EQT_realism { get; set; }
        public decimal EQT_self_awareness { get; set; }
        public decimal EQT_self_actualization { get; set; }
        public decimal EQT_optimism { get; set; }
        public decimal EQT_happiness { get; set; }
        public decimal EQT_Tolerating_mental_stress { get; set; }
        public decimal EQT_Impulse_control { get; set; }
        public decimal EQT_flexibility { get; set; }
        public decimal EQT_responsibility { get; set; }
        public decimal EQT_freedom { get; set; }
        public decimal EQT_Self_esteem { get; set; }
        public decimal EQT_Problem_Solving { get; set; }
        public decimal EQT_Sympathy { get; set; }
        public decimal EQT_interpersonal_relationships { get; set; }
        public decimal EQT_Total { get; set; }
        public int EQT_Pr_Id_Fk { get; set; }
        public DateTime EQT_Test_Date { get; set; }
        public int EQT_Last_Record { get; set; }
        public int EQT_Pr_Type { get; set; }
        public string EQT_User_ID { get; set; }
        public int EQT_Request_ID { get; set; }
        public string RET_Employee_FullName { get; set; }
        public string EQUser_FullName { get; set; }
    }
    //تغییرات ویو مدل وظایف
    public class TM_Standard_Task_ViewModel
    {
        [Key]
        public int TSK_Id { get; set; }
        public string TSK_Title { get; set; }
        public int TSK_ChangeTypeId_Fk { get; set; }
        public string TSK_DeveloperId_Fk { get; set; }
        public int TSK_Status { get; set; }
        public DateTime? TSK_Create_Date { get; set; }
        public string TSK_Creator_User_Id_Fk { get; set; }
        public bool TSK_IsDeleted { get; set; }
        public string TSK_Creator_FullName { get; set; }
        public string TSK_Developer_FullName { get; set; }
        public string TSK_ChangeType_Name { get; set; }
        public int TSK_Checklist_Retry_Count { get; set; }
    }

    //امکان آپلود فایل در آیتم ها
    public class TM_Standard_Item_Attachments_List_Query_ViewModel

    {
        public List<TM_Standard_Item_Attachments_Query> TM_Standard_Item_Attachments_List_Query_All { get; set; }

    }
    //درخواست اطلاعیه
    public class TM_Notice_Request_ViewModel
    {
        [Key]
        public int NR_Id { get; set; }
        public string NR_Subject { get; set; }
        public string NR_Content { get; set; }
        public DateTime? NR_Notification_Date { get; set; }
        public DateTime? NR_Release_Date { get; set; }
        public int NR_Status { get; set; }
        public string NR_CreatedBy_FK { get; set; }
        public DateTime? NR_Created_Date { get; set; }
        public bool NR_IsDeleted { get; set; }
        public string NR_Created_FullName { get; set; }
        public string NR_Notification_Date_Text { get; set; }
        public string NR_Release_Date_Text { get; set; }
    }

    public class TM_Notice_Request_ViewModel_Query
    {
        [Key]
        public int NR_Id { get; set; }
        public string NR_Subject { get; set; }
        public string NR_Content { get; set; }
        public DateTime? NR_Notification_Date { get; set; }
        public DateTime? NR_Release_Date { get; set; }
        public int NR_Status { get; set; }
        public string NR_CreatedBy_FK { get; set; }
        public DateTime? NR_Created_Date { get; set; }
        public bool NR_IsDeleted { get; set; }
        public string NR_Created_FullName { get; set; }
    }

    public class TM_Notice_Request_ViewModel_pagging
    {
        public List<TM_Notice_Request_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    //Standard_Knowlage
    public class TM_Standard_Knowledge_ViewModel
    {
        public int SKN_Id { get; set; }
        public int SKN_StandardItemId_FK { get; set; }
        //public string SKN_StandardItemName { get; set; }
        public string SKN_Title { get; set; }
        public string SKN_Description { get; set; }
        public string SKN_Type { get; set; }
        public string SKN_Tags { get; set; }
        public int? SKN_Priority { get; set; }
        public bool SKN_IsActive { get; set; }
        public DateTime SKN_CreateDate { get; set; }
        public string SKN_CreatorUserId_FK { get; set; }
        public string SKN_CreatorUserFullName { get; set; }
        public DateTime? SKN_LastUpdateDate { get; set; }
    }
    public class TM_Standard_Knowledge_ViewModel_pagging
    {
        public List<TM_Standard_Knowledge_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    //BranchesRequest_Attanchments
    public class TM_BranchesRequest_Attachments_List_Query_ViewModel

    {
        public List<TM_BranchesRequest_Attachments_Query> TM_BranchesRequest_Attachments_Query_All { get; set; }

    }
    //Clue_Sources
    public class TM_Clue_Sources_ViewModel
    {
        [Key]
        public int CS_Id { get; set; }
        public string CS_Title { get; set; }
        public string CS_Description { get; set; }
        public string CS_Creator_User_Id_Fk { get; set; }
        public string CS_Creator_User_FullName { get; set; }
        public DateTime CS_Create_Date { get; set; }
        public bool CS_IsDeleted { get; set; }
    }
    public class TM_Clue_Sources_ViewModel_pagging
    {
        public List<TM_Clue_Sources_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class Excell_Allocation
    {
        [Key]
        public int Prt_Id { get; set; }
        public string Prt_Show_Name { get; set; }
        public string Prt_Main_Tel { get; set; }
        public int AssignmentCFU_Id { get; set; }
        public DateTime AssignmentDate { get; set; }
        public string AssignmentExpertName { get; set; }
        public string CAA_Area_Name { get; set; }
        public int LastCFU_Id { get; set; }
        public int ExpertLastStatus { get; set; }
        public DateTime ExpertLastUpdateDate { get; set; }
        public string ExpertLastDescription { get; set; }
        public int? LastTalkId { get; set; }
        public DateTime? LastTalkDate { get; set; }
        public string LastTalkSubject { get; set; }
        public string LastTalkDescription { get; set; }
        public int? LastTalkStatus { get; set; }
        public int? LastTalkComunicateType { get; set; }
    }
    public class TempCheck
    {
        public int CFU_Area_Code { get; set; }
    }
    #region موافقت نامه شایستگی

    //موافقت نامه شایستگی

    public class TM_Qualification_Agreement_ViewModel
    {
        [Key]
        public int QA_Id { get; set; }
        public string QA_Personnel_Id_Fk { get; set; }
        public int QA_Part_Id_Fk { get; set; }
        public string QA_Technical_Skill { get; set; }
        public string QA_DevelopmentPlan { get; set; }
        public int QA_Status { get; set; }
        public string QA_CreatedBy_Fk { get; set; }
        public DateTime? QA_Created_Date { get; set; }
        public bool QA_IsDeleted { get; set; }
        public string QA_Created_FullName { get; set; }
        public string QA_Personnel_FullName { get; set; }
        public string QA_Part_Name { get; set; }
    }

    //ویو مدل موافقت نامه شایستگی برای جدول داینامیک
    public class TM_Qualification_Agreement_ViewModel_Dyn_Table
    {
        [Key]
        public int QA_Id { get; set; }
        public string QA_Personnel_Id_Fk { get; set; }
        public int QA_Part_Id_Fk { get; set; }
        public string QA_Technical_Skill { get; set; }
        public string QA_DevelopmentPlan { get; set; }
        public int QA_Status { get; set; }
        public string QA_CreatedBy_Fk { get; set; }
        public DateTime? QA_Created_Date { get; set; }
        public bool QA_IsDeleted { get; set; }
        public string QA_Created_FullName { get; set; }
        public string QA_Personnel_FullName { get; set; }
        public string QA_Part_Name { get; set; }
        public string QA_CompetenciesList { get; set; }
    }

    public class TM_Qualification_Agreement_ViewModel_pagging
    {
        public List<TM_Qualification_Agreement_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }


    //شاخص های شایستگی

    public class TM_Competency_Indicators_ViewModel
    {
        [Key]
        public int CI_Id { get; set; }
        public string CI_Title { get; set; }
        public int CI_Type { get; set; }
        public string CI_Definition { get; set; }
        public string CI_Examples { get; set; }
        public int CI_QualificationAgr_Id_Fk { get; set; }
        public string CI_CreatedBy_Fk { get; set; }
        public DateTime? CI_Created_Date { get; set; }
        public bool CI_IsDeleted { get; set; }
        public string CI_Created_FullName { get; set; }
    }

    //ویو مدل شاخص های شایستگی برای جدول داینامیک
    public class TM_Competency_Indicators_ViewModel_Dyn_Table
    {
        //public int? CI_Id { get; set; }
        public string CI_Title { get; set; }
        public int CI_Type { get; set; }
        public string CI_Definition { get; set; }
        public string CI_Examples { get; set; }
        public int? CI_QualificationAgr_Id_Fk { get; set; }
    }

    public class TM_Competency_Indicators_ViewModel_Dyn_Table_Edit
    {
        public string CI_Title { get; set; }
        public int CI_Type { get; set; }
        public string CI_Definition { get; set; }
        public string CI_Examples { get; set; }
        public int CI_QualificationAgr_Id_Fk { get; set; }
    }

    //ویو مدل شاخص ها برای استیمول

    public class CompetencyTitleVM
    {
        public string Title { get; set; }
    }

    #endregion
    //Request_For_Resignatin
    public class TM_Request_For_Resignatin_ViewModel_pagging
    {
        public List<TM_Request_For_Resignatin_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class CountResult
    {
        public int TotalCount { get; set; }
    }
    #region  درخواست ملاقات با مدیریت
    //درخواست ملاقات با مدیریت
    public class TM_Request_For_Meeting_ViewModel
    {
        [Key]
        public int ReqMeet_Id { get; set; }
        public DateTime? ReqMeet_Requester_Date { get; set; }
        public string ReqMeet_Requester_User_Id_Fk { get; set; }
        public string ReqMeet_Requester_User_FullName { get; set; }
        public int ReqMeet_Urgency { get; set; }
        public int ReqMeet_Subject_Type { get; set; }
        public string ReqMeet_Subject_Title { get; set; }
        public string ReqMeet_Requester_Summary { get; set; }
        public int ReqMeet_Meeting_Length { get; set; }
        public int ReqMeet_Status { get; set; }
        public DateTime? ReqMeet_Meeting_Date { get; set; }
        public string ReqMItem_Referred_Name { get; set; }
        public string ReqMeet_Meeting_Time { get; set; }
        public string ReqMeet_Description { get; set; }
        public DateTime? ReqMeet_Needed_Date { get; set; }
        public string Image { get; set; }
        public int ReqMeet_Meeting_Type { get; set; }
        public bool ReqMeet_IsDeleted { get; set; }
    }
    public class TM_Request_For_Meeting_Query
    {
        [Key]
        public int ReqMeet_Id { get; set; }
        public DateTime? ReqMeet_Requester_Date { get; set; }
        public string ReqMeet_Requester_User_Id_Fk { get; set; }
        public string ReqMeet_Requester_User_FullName { get; set; }
        public int ReqMeet_Urgency { get; set; }
        public int ReqMeet_Subject_Type { get; set; }
        public string ReqMeet_Subject_Title { get; set; }
        public string ReqMeet_Requester_Summary { get; set; }
        public int ReqMeet_Meeting_Length { get; set; }
        public int ReqMeet_Status { get; set; }
        public DateTime? ReqMeet_Meeting_Date { get; set; }
        public string ReqMeet_Meeting_Time { get; set; }
        public string ReqMeet_Description { get; set; }
        public DateTime? ReqMeet_Needed_Date { get; set; }
        public string Image { get; set; }
        public int ReqMeet_Meeting_Type { get; set; }
        public bool ReqMeet_IsDeleted { get; set; }
    }
    public class TM_Request_For_Meeting_Create_Edit_ViewModel
    {
        [Key]
        public int ReqMeet_Id { get; set; }
        public DateTime? ReqMeet_Requester_Date { get; set; }
        public string ReqMeet_Requester_Date_Text { get; set; }
        public string ReqMeet_Requester_User_Id_Fk { get; set; }
        public string ReqMeet_Requester_User_FullName { get; set; }
        public int ReqMeet_Urgency { get; set; }
        public int ReqMeet_Subject_Type { get; set; }
        public string ReqMeet_Subject_Title { get; set; }
        public string ReqMeet_Requester_Summary { get; set; }
        public int ReqMeet_Meeting_Length { get; set; }
        public int ReqMeet_Status { get; set; }
        public DateTime? ReqMeet_Meeting_Date { get; set; }
        public string ReqMeet_Meeting_Date_Text { get; set; }
        public string ReqMeet_Meeting_Time { get; set; }
        public string ReqMeet_Description { get; set; }
        public DateTime? ReqMeet_Needed_Date { get; set; }
        public string ReqMeet_Needed_Date_Text { get; set; }
        public string persons { get; set; }
        public int ReqMeet_Meeting_Type { get; set; }
        public bool ReqMeet_IsDeleted { get; set; }
    }

    public class TM_Request_For_Meeting_ViewModel_pagging
    {
        public List<TM_Request_For_Meeting_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    #endregion

    #region وقایع حساس

    public class TM_Sensitive_Event_ViewModel
    {
        [Key]
        public int SE_Id { get; set; }
        public int SE_Qualification_Agreement_Id_Fk { get; set; }
        public int SE_Event_Type { get; set; }
        public string SE_Event_Description { get; set; }
        public DateTime? SE_Event_Date { get; set; }
        public string SE_CreatedBy_Fk { get; set; }
        public DateTime? SE_Created_Date { get; set; }
        public bool SE_IsDeleted { get; set; }
        public string SE_Created_FullName { get; set; }
        public string SE_Event_Date_Text { get; set; }
    }

    public class TM_Sensitive_Event_ViewModel_Query
    {
        [Key]
        public int SE_Id { get; set; }
        public int SE_Qualification_Agreement_Id_Fk { get; set; }
        public int SE_Event_Type { get; set; }
        public string SE_Event_Description { get; set; }
        public DateTime? SE_Event_Date { get; set; }
        public string SE_CreatedBy_Fk { get; set; }
        public DateTime? SE_Created_Date { get; set; }
        public bool SE_IsDeleted { get; set; }
        public string SE_Created_FullName { get; set; }
    }

    public class Work_Event_ViewModel
    {
        public int Work_Event_Type { get; set; }
        public string Work_Event_Description { get; set; }
        public string Work_Event_Date { get; set; }
    }

    public class Behavioral_Event_ViewModel
    {
        public int Behavioral_Event_Type { get; set; }
        public string Behavioral_Event_Description { get; set; }
        public string Behavioral_Event_Date { get; set; }
    }

    #endregion
    //Cooperation_End_Survey
    public class TM_Cooperation_End_Survey_ViewModel
    {
        public int CES_Id { get; set; }
        public string CES_Creator_User_Id_Fk { get; set; }
        public string CES_Creator_User_FullName { get; set; }
        public DateTime CES_Create_Date { get; set; }
        public bool CES_IsDeleted { get; set; }
        public string CES_Personnel_Code { get; set; }
        public string CES_Personnel_Post { get; set; }
        public int CES_Part { get; set; }
        public string CES_PartName { get; set; }
        public string CES_Unit_Manager_Id_Fk { get; set; }
        public string CES_Unit_Manager_Name { get; set; }
        public string CES_Unit_Direct_Manager_Id_Fk { get; set; }
        public string CES_Unit_Direct_Manager_Name { get; set; }
        public string CES_Work_Begin_Date { get; set; }
        public string CES_Work_End_Date { get; set; }
        public string CES_Leave_Main_Reason { get; set; }
        public string CES_Leave_Time { get; set; }
        public string CES_Attraction_Reason { get; set; }
        public string CES_Recommendations { get; set; }
        public string CES_Suggestions { get; set; }
        public string CES_HR_Final_Opinion { get; set; }
        public string CES_Ceo_Final_Opinion { get; set; }
        public int CES_Status { get; set; }
        public bool CES_IsAllowShow { get; set; }
        public string questionsJson { get; set; }
    }
    public class TM_Cooperation_End_Survey_ViewModel_pagging
    {
        public List<TM_Cooperation_End_Survey_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    //Survey_Question
    public class TM_Survey_Question_ViewModel
    {
        public int SQ_Id { get; set; }
        public string SQ_Question_Title { get; set; }
        public bool SQ_IsActive { get; set; }
        public string SQ_Creator_User_Id_Fk { get; set; }
        public string SQ_Creator_User_FullName { get; set; }
        public DateTime SQ_Create_Date { get; set; }
        public int SQ_Form_Code { get; set; }
        public string SQ_Form_Name { get; set; }
    }
    public class TM_Survey_Question_ViewModel_pagging
    {
        public List<TM_Survey_Question_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    //TM_CooperationEnd_Questions
    public class CooperationEndQuestionDto
    {
        public int CEQ_Survey_Question_Id_Fk { get; set; }

        public int CEQ_Answer { get; set; }
    }
    public class SalesArea
    {
        public long SalesAreaID { get; set; }
        public string Name { get; set; }
    }
    #region  درخواست وام
    //درخواست وام

    public class TM_Request_For_Loan_ViewModel

    {
        [Key]
        public int Loan_Id { get; set; }
        public DateTime Loan_Create_Date { get; set; }
        public string Loan_User_Id_Fk { get; set; }
        [DisplayFormat(DataFormatString = "{0:0}", ApplyFormatInEditMode = true)]
        public Decimal Loan_Price { get; set; }
        public string Loan_Reason { get; set; }
        public string Loan_Comeback_Duration { get; set; }
        public string Loan_Desc { get; set; }
        public int Loan_Status { get; set; }
        public string Loan_Requester_FullName { get; set; }
        public string Loan_Result { get; set; }
        public string Trs_Creator_User_Id_Fk { get; set; }
        public string Trs_Creator_User_Text_Fk { get; set; }
        public string Trs_Status_Reason { get; set; }
        public int? Act_Status_His { get; set; }
        public string ActHis_Result { get; set; }
        public string Act_User_Worker_History_Full_Name { get; set; }
        public string ActHis_Worker_User_Id_Fk { get; set; }
        public string Loan_Reviewer_View { get; set; }
        public DateTime? Loan_Payment_Time { get; set; }
        public string Loan_Payment_Time_Text { get; set; }
        public int? Loan_Marital_Status { get; set; }
        public int? Loan_NumberOfChildren { get; set; }
        public DateTime? Loan_Start_Date { get; set; }
        public string Loan_Start_Date_Text { get; set; }
        public DateTime? Loan_Last_Annuity_Received { get; set; }
        public string Loan_Last_Annuity_Received_Text { get; set; }
        public DateTime? Loan_Received_Date { get; set; }
        public string Loan_Received_Date_Text { get; set; }
        [DisplayFormat(DataFormatString = "{0:0}", ApplyFormatInEditMode = true)]
        public Decimal? Loan_Remainder { get; set; }
        public int? Loan_History_Year { get; set; }
        public int? Loan_History_Month { get; set; }
        public int? Loan_History_Day { get; set; }
        public string Loan_Unit_Name { get; set; }
        public string Loan_Post { get; set; }
        public string Loan_Personel_Name { get; set; }
        public long? Loan_Personel_Id { get; set; }
        public bool Loan_IsDeleted { get; set; }
    }

    public class TM_Request_For_Loan_ViewModel_pagging
    {
        public List<TM_Request_For_Loan_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    #endregion
    public class TM_Activity_ViewModel_pagging
    {
        public List<TM_Activity_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    #region درخواست تبیلغات

    //ویو مدل اصلی درخواست تبلیغات
    public class TM_Advertisement_Request_ViewModel
    {
        [Key]
        public int AR_Id { get; set; }
        public string AR_Message_Subject { get; set; }
        public string AR_Message_Text { get; set; }
        public DateTime? AR_Send_Date { get; set; }
        public string AR_Description { get; set; }
        public int AR_Status { get; set; }
        public string AR_CreatedBy_FK { get; set; }
        public DateTime? AR_Created_Date { get; set; }
        public bool AR_IsDeleted { get; set; }
        public string AR_Created_FullName { get; set; }
        public string AR_Send_Date_Text { get; set; }
    }

    //  ویو مدل درخواست تبلیغات برای کوئری
    public class TM_Advertisement_Request_ViewModel_Query
    {
        [Key]
        public int AR_Id { get; set; }
        public string AR_Message_Subject { get; set; }
        public string AR_Message_Text { get; set; }
        public DateTime? AR_Send_Date { get; set; }
        public string AR_Description { get; set; }
        public int AR_Status { get; set; }
        public string AR_CreatedBy_FK { get; set; }
        public DateTime? AR_Created_Date { get; set; }
        public bool AR_IsDeleted { get; set; }
        public string AR_Created_FullName { get; set; }
    }

    //ویو مدل تبلیغات برای جدول داینامیک
    public class TM_Advertisement_Request_ViewModel_Dyn_Table
    {
        [Key]
        public int AR_Id { get; set; }
        public string AR_Message_Subject { get; set; }
        public string AR_Message_Text { get; set; }
        public DateTime? AR_Send_Date { get; set; }
        public string AR_Description { get; set; }
        public int AR_Status { get; set; }
        public string AR_CreatedBy_FK { get; set; }
        public DateTime? AR_Created_Date { get; set; }
        public bool AR_IsDeleted { get; set; }
        public string AR_Created_FullName { get; set; }
        public string AR_Send_Date_Text { get; set; }
        public string AR_ContactList { get; set; }
    }

    public class TM_Advertisement_Request_ViewModel_pagging
    {
        public List<TM_Advertisement_Request_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    //ویو مدل مخاطبین
    public class TM_Contacts_For_Adver_ViewModel
    {
        [Key]
        public int CFA_Id { get; set; }
        public int CFA_Advertisement_Id_Fk { get; set; }
        public string CFA_FullName { get; set; }
        public string CFA_Phone_Number { get; set; }
        public string CFA_CreatedBy_FK { get; set; }
        public DateTime? CFA_Created_Date { get; set; }
        public bool CFA_IsDeleted { get; set; }
        public string CFA_Created_FullName { get; set; }
    }

    //ویو مدل مخاطبین برای جدول داینامیک
    public class TM_Contacts_For_Adver_ViewModel_Dyn_Table
    {
        [Key]
        public int? CFA_Advertisement_Id_Fk { get; set; }
        public string CFA_FullName { get; set; }
        public string CFA_Phone_Number { get; set; }
    }


    public class TM_Contacts_For_Adver_ViewModel_Dyn_Table_Edit
    {
        [Key]
        public int CFA_Advertisement_Id_Fk { get; set; }
        public string CFA_FullName { get; set; }
        public string CFA_Phone_Number { get; set; }
    }

    #endregion
    public class TM_Improgress_Projects_ViewModel_pagging
    {
        public List<TM_Improgress_Projects_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    //Employee_ViewModel
    public class Employee_ViewModel_pagging
    {
        public List<Employee_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    //TM_PartyEmployee_Education
    public class TM_PartyEmployee_Education_ViewModel
    {
        public int PEE_Id { get; set; }
        public int PEE_PE_Id_Fk { get; set; }
        public int PEE_Major_Id_Fk { get; set; }
        public string PEE_Major_Name { get; set; }
        public string PEE_University_Name { get; set; }
    }
    //ویو مدل گزارش گیری بخش سوالا و جوابها
    public class CooperationEndQuestionReport_ViewModel
    {
        public string SQ_Question_Title { get; set; }
        public int CEQ_Answer { get; set; }
        public string Answer_Text
        {
            get
            {
                switch (CEQ_Answer)
                {
                    case 1: return "خیلی زیاد";
                    case 2: return "زیاد";
                    case 3: return "متوسط";
                    case 4: return "کم";
                    case 5: return "خیلی کم";
                    default: return "";
                }
            }
        }
    }
    public class Broker_Name
    {
        [Key]
        public long BrokerID { get; set; }
        public string FullName { get; set; }
    }
    public class Plant
    {
        [Key]
        public long PlantID { get; set; }
        public string Name { get; set; }
    }
    public class ShippingPoint
    {
        [Key]
        public long ShippingPointID { get; set; }
        public string Name { get; set; }
    }
    //Request_Employee_Test
    public class TM_Request_Employee_Test_ViewModel_pagging
    {
        public List<TM_Request_Employee_Test_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }


    //Factory
    public class TM_Party_Main_ViewModel_pagging
    {
        public List<TM_Party_Main_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    public class TM_Database_Operation_Request_ViewModel_pagging
    {
        public List<TM_Database_Operation_Request_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Educations_Books_LoanRequest_ViewModel
    {
        [Key]
        public int EBLR_Id { get; set; }
        public int EBLR_BookId { get; set; }
        public string Edu_Book_Name { get; set; }
        public string Edu_Book_Writer { get; set; }
        public int EBLR_Number_Day_Loan { get; set; }
        public int EBLR_Status { get; set; }
        public string EBLR_User_Id_Fk { get; set; }
        public string User_FullName { get; set; }

        [System.ComponentModel.DataAnnotations.Schema.NotMapped]
        public string EBLR_Requestor_Unit_Name { get; set; }//14050813


        public DateTime EBLR_CreateDate { get; set; }
        public bool EBLR_IsDeleted { get; set; }

        public string EBLR_Requestor_Id_Fk { get; set; }
        public string EBLR_Requestor_Name { get; set; }
        public string EBLR_Phone_Number { get; set; }

        public DateTime? EBLR_ReturnDate { get; set; }
        public string EBLR_ReturnDate_Text { get; set; }
        public int DelayDay { get; set; }

        public DateTime? EBLR_GivingDate { get; set; }
        public string EBLR_GivingDate_Text { get; set; }
    }
    public class TM_Buy_Completed_Party_Main_ViewModel
    {
        [Key]
        public int Prt_Id { get; set; }
        public int Prt_P_C { get; set; }
        public int Prt_Type { get; set; }
        public int Prt_Gender { get; set; }
        public string Prt_First_Name { get; set; }
        public string Prt_Last_Name { get; set; }
        public string Prt_Company_Name { get; set; }
        public string Prt_Person_NationalID { get; set; }
        public string Prt_Company_NationalID { get; set; }
        public string Prt_Nationality { get; set; }
        public string Prt_Religion { get; set; }
        public string Prt_IDNumber { get; set; }
        public string Prt_IDSerial { get; set; }
        public string Prt_FatherName { get; set; }
        public int Prt_BirthPlace_Id_Fk { get; set; }
        public DateTime? Prt_BirthDate { get; set; }
        public DateTime? Prt_IssuanceDate { get; set; }
        public int Prt_IssuancePlace_Id_Fk { get; set; }
        public string Prt_LastModifier_User_Id_Fk { get; set; }
        public DateTime Prt_LastModificationDate { get; set; }
        public string Prt_Mobile_Tel { get; set; }
        public string Prt_Main_Tel { get; set; }
        public string Prt_Office_Tel { get; set; }
        public string Prt_Factory_Tel { get; set; }
        public string Prt_Internal_Tel { get; set; }
        public string Prt_Fax_Tel { get; set; }
        public string Prt_Email { get; set; }
        public string Prt_WebSite { get; set; }
        public int Prt_Post { get; set; }
        public string Prt_Post_Title { get; set; }
        public int Prt_Last_Status { get; set; }
        public int Prt_Industry_Id_Fk { get; set; }
        public int Prt_Sub_Industry_Id_Fk { get; set; }
        public string Prt_Request_Product_Name { get; set; }
        public string Prt_Request_Product_Type { get; set; }
        public int Prt_Country_Id_Fk { get; set; }
        public int Prt_State_Id_Fk { get; set; }
        public int Prt_City_Id_Fk { get; set; }
        public int Prt_Area_Id_Fk { get; set; }
        public string Prt_PostCode { get; set; }
        public string Prt_Address { get; set; }
        public string Prt_Description { get; set; }
        public string Prt_Creator_User_Id_Fk { get; set; }
        public long Prt_By_User_Id_Fk { get; set; }
        public DateTime? Prt_Create_Date { get; set; }
        public string Prt_User_First_Name { get; set; }
        public string Prt_User_Last_Name { get; set; }
        public string Branch_Name { get; set; }
        public int? Prt_Buy_Model { get; set; }
        public int? Prt_Buy_Amount { get; set; }
        public int? Prt_Parish_Id_Fk { get; set; }
        public string persons { get; set; }
        public string Campains { get; set; }
        public string tels { get; set; }
        public string Address { get; set; }
        public string Prt_Instagram { get; set; }
        public string Prt_WhatsApp { get; set; }
        public string Prt_Telegram { get; set; }
        public string Prt_RegistrationNumber { get; set; }
        public string Prt_Company_Owner { get; set; }
        public string Prt_Company_Owner_Tel { get; set; }
        public DateTime? Prt_RegistrationDate { get; set; }
        public string Prt_RegistrationDate_Text { get; set; }
        public string Prt_Buy_Sell_Type { get; set; }
        public string Prt_Buy_Sell_Type_Text { get; set; }
        public string State_Name { get; set; }
        public int? Prt_Type_Ownership { get; set; }
        public int? Prt_Settlement_Type { get; set; }
        public decimal? Validation_Amount { get; set; }  //میزان اعتبار
    }
    public class TM_Buy_Completed_Party_Main_Query
    {
        [Key]
        public int Prt_Id { get; set; }
        public int Prt_P_C { get; set; }
        public int Prt_Type { get; set; }
        public int Prt_Gender { get; set; }
        public string Prt_First_Name { get; set; }
        public string Prt_Last_Name { get; set; }
        public string Prt_Company_Name { get; set; }
        public string Prt_Person_NationalID { get; set; }
        public string Prt_Company_NationalID { get; set; }
        public string Prt_Nationality { get; set; }
        public string Prt_Religion { get; set; }
        public string Prt_IDNumber { get; set; }
        public string Prt_IDSerial { get; set; }
        public string Prt_FatherName { get; set; }
        public int Prt_BirthPlace_Id_Fk { get; set; }
        public DateTime? Prt_BirthDate { get; set; }
        public DateTime? Prt_IssuanceDate { get; set; }
        public int Prt_IssuancePlace_Id_Fk { get; set; }
        public string Prt_LastModifier_User_Id_Fk { get; set; }
        public DateTime Prt_LastModificationDate { get; set; }
        public string Prt_Mobile_Tel { get; set; }
        public string Prt_Main_Tel { get; set; }
        public string Prt_Office_Tel { get; set; }
        public string Prt_Factory_Tel { get; set; }
        public string Prt_Internal_Tel { get; set; }
        public string Prt_Fax_Tel { get; set; }
        public string Prt_Email { get; set; }
        public string Prt_WebSite { get; set; }
        public int Prt_Post { get; set; }
        public string Prt_Post_Title { get; set; }
        public int Prt_Last_Status { get; set; }
        public int Prt_Industry_Id_Fk { get; set; }
        public int Prt_Sub_Industry_Id_Fk { get; set; }
        public string Prt_Request_Product_Name { get; set; }
        public string Prt_Request_Product_Type { get; set; }
        public int Prt_Country_Id_Fk { get; set; }
        public int Prt_State_Id_Fk { get; set; }
        public int Prt_City_Id_Fk { get; set; }
        public int Prt_Area_Id_Fk { get; set; }
        public string Prt_PostCode { get; set; }
        public string Prt_Address { get; set; }
        public string Prt_Description { get; set; }
        public string Prt_Creator_User_Id_Fk { get; set; }
        public long Prt_By_User_Id_Fk { get; set; }
        public DateTime? Prt_Create_Date { get; set; }
        public string Prt_User_First_Name { get; set; }
        public string Prt_User_Last_Name { get; set; }
        public int? Prt_Parish_Id_Fk { get; set; }
        public string Branch_Name { get; set; }
        public int? Prt_Buy_Model { get; set; }
        public int? Prt_Buy_Amount { get; set; }
        public string Prt_Instagram { get; set; }
        public string Prt_WhatsApp { get; set; }
        public string Prt_Telegram { get; set; }
        public string Prt_RegistrationNumber { get; set; }
        public string Prt_Company_Owner { get; set; }
        public string Prt_Company_Owner_Tel { get; set; }
        public DateTime? Prt_RegistrationDate { get; set; }
        public string Prt_Buy_Sell_Type { get; set; }
        public string Prt_Buy_Sell_Type_Text { get; set; }
        public string State_Name { get; set; }
        public int? Prt_Type_Ownership { get; set; }
        public int? Prt_Settlement_Type { get; set; }
        public decimal? Validation_Amount { get; set; }  //میزان اعتبار
    }

    public class TM_Buy_Completed_Party_Main_ViewModel_pagging
    {
        public List<TM_Buy_Completed_Party_Main_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    //اعتبار سنجی

    public class TM_Entity_Validation_ViewModel
    {
        [Key]
        public int EV_Id { get; set; }
        public int EV_Supplier_ID_Fk { get; set; }
        public decimal EV_Validation_Amount { get; set; }
        public string EV_Description { get; set; }
        public DateTime? EV_Created_Date { get; set; }
        public string EV_CreatedBy_FK { get; set; }
        public string EV_Created_FullName { get; set; }
    }

    //بازرسی تامین کنندگان
    public class TM_Supplier_Inspection_ViewModel
    {
        [Key]
        public int SI_ID { get; set; }
        public int SI_Supplier_ID_Fk { get; set; }
        public string SI_Inspector_ID { get; set; }
        public DateTime? SI_Inspection_Date { get; set; }
        public string SI_Inspection_Time_Input { get; set; }
        public string SI_Inspection_Time_Exit { get; set; }
        public string SI_Inspection_Time { get; set; }
        public int SI_Appearance_Collection { get; set; }
        public int SI_Equipment_Machinery { get; set; }
        public int SI_Storage_Status { get; set; }
        public int SI_Environmental_Cleaning { get; set; }
        public int SI_Workshop_Safety { get; set; }
        public int SI_Activity_Permits { get; set; }
        public string SI_Permit_Type { get; set; }
        public int SI_Official_Invoice { get; set; }
        public int SI_Credibility_Work_History { get; set; }
        public string SI_Report_Explanation { get; set; }
        public string SI_Suggestions { get; set; }
        public DateTime? SI_Created_Date { get; set; }
        public string SI_CreatedBy_FK { get; set; }
        public bool SI_IsDeleted { get; set; }
        public string SI_Created_FullName { get; set; }
        public string SI_Inspector_FullName { get; set; }
        public string SI_Inspection_Date_Text { get; set; }
    }

    //بازرسی تامین کنندگان کوئری
    public class TM_Supplier_Inspection_ViewModel_Query
    {
        [Key]
        public int SI_ID { get; set; }
        public int SI_Supplier_ID_Fk { get; set; }
        public string SI_Inspector_ID { get; set; }
        public DateTime? SI_Inspection_Date { get; set; }
        public string SI_Inspection_Time_Input { get; set; }
        public string SI_Inspection_Time_Exit { get; set; }
        public string SI_Inspection_Time { get; set; }
        public int SI_Appearance_Collection { get; set; }
        public int SI_Equipment_Machinery { get; set; }
        public int SI_Storage_Status { get; set; }
        public int SI_Environmental_Cleaning { get; set; }
        public int SI_Workshop_Safety { get; set; }
        public int SI_Activity_Permits { get; set; }
        public string SI_Permit_Type { get; set; }
        public int SI_Official_Invoice { get; set; }
        public int SI_Credibility_Work_History { get; set; }
        public string SI_Report_Explanation { get; set; }
        public string SI_Suggestions { get; set; }
        public DateTime? SI_Created_Date { get; set; }
        public string SI_CreatedBy_FK { get; set; }
        public bool SI_IsDeleted { get; set; }
        public string SI_Created_FullName { get; set; }
        public string SI_Inspector_FullName { get; set; }
    }
    //ویو مدل خروجی اکسل تغییر وضعیت
    public class Excell_Lead_StatusHistory
    {
        public int Prt_Id { get; set; }
        public string Prt_First_Name { get; set; }
        public string Prt_Last_Name { get; set; }
        public string Prt_Show_Name { get; set; }
        public DateTime ASH_CreateDate { get; set; }
        public string ASH_Creator_User_Id_Fk { get; set; }
        public string ASH_Creator_User_FullName { get; set; }
        public int ASH_Form_Id_FK { get; set; }
        public int ASH_Record_Id_FK { get; set; }
        public int ASH_FromStatus { get; set; }
        public int ASH_ToStatus { get; set; }
        public int ASH_Last_TypeStatus { get; set; }
        public int ASH_Last_Status { get; set; }
    }
    //ویو مدل برای نشان دادن نام سرنخ
    public class Show_Name_Clue
    {
        public int Prt_Id { get; set; }
        public int Prt_Type { get; set; }
        public bool Prt_IsDeleted { get; set; }
        public int Prt_Last_Status { get; set; }
        public string Prt_Show_Name { get; set; }
    }
    public class List_RahKala
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public int? State { get; set; }
    }
    public class PaymentAgreement
    {
        [Key]
        public long PaymentAgreementID { get; set; }
        public string Title { get; set; }
    }
    //ویو مدل پیامک
    public class TM_Adver_SMS_ViewModel
    {
        [Key]
        public int AS_Id { get; set; }
        public string AS_Subject { get; set; }
        public string AS_Goal { get; set; }
        public DateTime? AS_Execution_Date { get; set; }
        public string AS_Execution_Time { get; set; }
        public string AS_Parts_Id { get; set; }
        public string AS_Parts_Name { get; set; }
        public string AS_Target_Segment { get; set; }
        public string AS_Source { get; set; }
        public int AS_Industry_Id_Fk { get; set; }
        public string AS_Geo_Location { get; set; }
        public string AS_SMS_Body { get; set; }
        public string AS_Result { get; set; }
        public string AS_Description { get; set; }
        public string AS_CreatedBy_FK { get; set; }
        public DateTime? AS_Created_Date { get; set; }
        public bool AS_IsDeleted { get; set; }
        public string AS_Created_FullName { get; set; }
        public string AS_Execution_Date_Text { get; set; }
        public string AS_Industry_Name { get; set; }
    }

    //ویو مدل کوئری پیامک
    public class TM_Adver_SMS_ViewModel_Query
    {
        [Key]
        public int AS_Id { get; set; }
        public string AS_Subject { get; set; }
        public string AS_Goal { get; set; }
        public DateTime? AS_Execution_Date { get; set; }
        public string AS_Execution_Time { get; set; }
        public string AS_Parts_Id { get; set; }
        public string AS_Parts_Name { get; set; }
        public string AS_Target_Segment { get; set; }
        public string AS_Source { get; set; }
        public int AS_Industry_Id_Fk { get; set; }
        public string AS_Geo_Location { get; set; }
        public string AS_SMS_Body { get; set; }
        public string AS_Result { get; set; }
        public string AS_Description { get; set; }
        public string AS_CreatedBy_FK { get; set; }
        public DateTime? AS_Created_Date { get; set; }
        public bool AS_IsDeleted { get; set; }
        public string AS_Created_FullName { get; set; }
        public string AS_Industry_Name { get; set; }
    }

    public class TM_Adver_SMS_ViewModel_pagging
    {
        public List<TM_Adver_SMS_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class QutationAndItemInfo
    {
        public long customerId { get; set; }
        public long salesOfficeId { get; set; }
        public long brokerId { get; set; }
        public string description { get; set; }
        public long salesAreaId { get; set; }
        public long payerAccountID { get; set; }
        public long paymentAgreementId { get; set; }
        //public long shippingPointID { get; set; }
        //public long plantId { get; set; }
        //public long inventoryId { get; set; }
        public decimal price { get; set; }
        public decimal additionAmount { get; set; }
        public decimal reductionAmount { get; set; }
        public string Items { get; set; }
    }
    public class QutationItemInfo
    {
        public string productId { get; set; }
        public string unitId { get; set; }
        public string quantity { get; set; }
        public string price { get; set; }
        public string description { get; set; }
        public string fee { get; set; }
        public string additionAmount { get; set; }
        public string reductionAmount { get; set; }
        public long PlantId { get; set; }
        public long Shiping_PointId { get; set; }
        public long StoreId { get; set; }

    }
    //LetterList
    public class TM_Adver_LetterList_ViewModel
    {
        public int ALL_Id { get; set; }
        public int MACT_Id { get; set; } //کدوم رکورد از درخواست مارکتینگ
        public string ALL_Craetor_User_Id_Fk { get; set; }
        public string ALL_Craetor_User_Full_Name { get; set; }
        public DateTime ALL_Create_Date { get; set; }
        public int ALL_Audience { get; set; }
        public int ALL_Part { get; set; }
        public string ALL_Part_Name { get; set; }
        public string ALL_Subject { get; set; }
        public long ALL_Customer_Id_Fk { get; set; }
        public string ALL_Customer_Full_Name { get; set; }
        public string ALL_Code { get; set; }
        public int ALL_Status { get; set; }
        public string ALL_Description { get; set; }
        public bool ALL_IsDeleted { get; set; }
    }
    public class TM_Adver_LetterList_ViewModel_pagging
    {
        public List<TM_Adver_LetterList_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Adver_LtterList_Attachment_Query_ViewModel

    {
        public List<TM_Adver_LtterList_Attachment_Query> TM_Adver_LtterList_Attachment_Query_All { get; set; }

    }
    public class Marketing_Actions_PartyList_ViewModel
    {
        public int MACT_Id { get; set; }
        public string MACT_Clue_Name { get; set; }
        public string MACT_Create_User_Full_Name { get; set; }
        public DateTime MACT_CreateDate { get; set; }
        public int Prt_Id { get; set; }
        public string Prt_Company_Name { get; set; }
        public string Prt_Post_Title { get; set; }
        public string Prt_Main_Tel { get; set; }
        public string Prt_PostCode { get; set; }
        public string Prt_City_Name { get; set; }
        public string Prt_Address { get; set; }
        public string Prt_Industry_Name { get; set; }
        public string Prt_Sub_Industry_Name { get; set; }
        public string Prt_Description { get; set; }
        public string connection_Party_Full_Name { get; set; }
        public string Prt_Request_Product_Name { get; set; }
    }
    public class Marketing_Actions_PartyList_ViewModel_pagging
    {
        public List<Marketing_Actions_PartyList_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Admin_ExtraSharpening_ViewModel
    {
        [Key]
        public int Ad_ExtraSharpening_Id { get; set; }
        public int Ad_Material { get; set; }
        public int Ad_Size_From { get; set; }
        public int Ad_Size_To { get; set; }
        public int Ad_Amount { get; set; }
        public int Ad_Factory { get; set; }
        public bool Ad_IsDeleted { get; set; }
        public string PM_Title { get; set; }
        public string Prt_Company_Name { get; set; }
        public DateTime? Ad_CreateDate { get; set; }
        public string Ad_Creator_User_Id_Fk { get; set; }
        public string Ad_Creator_User_Full_Name { get; set; }
    }
    public class TM_Admin_ExtraSharpening_ViewModel_pagging
    {
        public List<TM_Admin_ExtraSharpening_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    //Buy_Invoice_Setting
    public class TM_Buy_Invoice_Setting_ViewModel
    {
        public int BIS_Id { get; set; }
        public string BIS_Creator_User_Id_Fk { get; set; }
        public string BIS_Creator_User_Full_Name { get; set; }
        public DateTime BIS_Create_Date { get; set; }
        public bool BIS_Is_Deleted { get; set; }
        public int BIS_Invoice_Type_Id { get; set; }
        //public string BIS_Invoice_Type_Name{ get; set; }
        public string BIS_Invoice_Text { get; set; }
    }
    public class TM_Buy_Invoice_Setting_ViewModel_pagging
    {
        public List<TM_Buy_Invoice_Setting_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class Party_Marketing_Action_ViewModel
    {
        [Key]

        public int MACT_Id { get; set; }
        public int MACT_ActionType { get; set; }
        public string MACT_Create_User_Id_Fk { get; set; }
        public string User_FullName { get; set; }
        public DateTime MACT_CreateDate { get; set; }
        public bool MACT_IsDone { get; set; }
        public string MACT_Letter_Send_User_Id_Fk { get; set; }
        public DateTime? MACT_Letter_Send_Date { get; set; }
        public long MACT_Clue_Prt_Id_FK { get; set; }
        public string MACT_Clue_Name { get; set; }
        public int MACT_AudienceType { get; set; }
    }
    public class TM_Marketing_Action_Type_ViewModel
    {
        [Key]
        public int MAT_ActionTypeId { get; set; }
        public string MAT_Title { get; set; }
        public string MAT_Description { get; set; }
        public string MAT_Create_User_Id_FK { get; set; }
        public string User_FullName { get; set; }
        public DateTime? MAT_CreateDate { get; set; }
        public bool MAT_IsDeleted { get; set; }

    }
    public class TM_Marketing_Action_Type_ViewModel_pagging
    {
        public List<TM_Marketing_Action_Type_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    //TM_Request_For_Gifts_Reasons
    public class TM_Request_For_Gifts_Reasons_ViewModel
    {
        public int RGR_Id { get; set; }
        public string RGR_Reason_Title { get; set; }
        public DateTime RGR_Create_Date { get; set; }
        public string RGR_Creator_User_Id_Fk { get; set; }
        public string RGR_Creator_User_Full_Name { get; set; }
        public bool RGR_IsDeleted { get; set; }

    }
    public class TM_Request_For_Gifts_Reasons_ViewModell_pagging
    {
        public List<TM_Request_For_Gifts_Reasons_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    #region تیکت های بهبود مستمر سازمانی

    //تاثیرات مشکل
    public class TM_Issue_Effects_ViewModel
    {
        [Key]
        public int IE_Id { get; set; }
        public string IE_Subject { get; set; }
        public string IE_Description { get; set; }
        public string IE_CreatedBy_FK { get; set; }
        public DateTime? IE_Created_Date { get; set; }
        public bool IE_IsDeleted { get; set; }
        public string IE_Created_FullName { get; set; }
    }

    public class TM_Issue_Effects_ViewModel_pagging
    {
        public List<TM_Issue_Effects_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    //فواید اجرای پیشنهاد
    public class TM_Suggestion_Benefits_ViewModel
    {
        [Key]
        public int SB_Id { get; set; }
        public string SB_Subject { get; set; }
        public string SB_Description { get; set; }
        public string SB_CreatedBy_FK { get; set; }
        public DateTime? SB_Created_Date { get; set; }
        public bool SB_IsDeleted { get; set; }
        public string SB_Created_FullName { get; set; }
    }

    public class TM_Suggestion_Benefits_ViewModel_pagging
    {
        public List<TM_Suggestion_Benefits_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    public class TM_Request_Organizitional_Incident_ViewModel_pagging
    {
        public List<TM_Request_Organizitional_Incident_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    #endregion
    #region درخواست فایل های اموزشی

    public class TM_Educations_CourseFile_Request_ViewModel
    {
        public int CFR_Id { get; set; }
        public string CFR_Crerator_UserId_Fk { get; set; }
        public string CFR_Crerator_UserName { get; set; }
        public DateTime? CFR_Crerate_Date { get; set; }
        public string CFR_File_Ids { get; set; }
        public string CFR_File_Names { get; set; }
        public string CFR_Unit_Supervisor_Id { get; set; }
        public string CFR_Unit_Supervisor_Name { get; set; }
        public int CFR_Storage { get; set; }
        public bool CFR_IsDeleted { get; set; }
        public int CFR_Status { get; set; }
        public string CFR_Description { get; set; }
        public string CFR_SystemNumber { get; set; }
        public long CFR_Requester_Id_Fk { get; set; }
        public string CFR_Requester_Full_Name { get; set; }

        [System.ComponentModel.DataAnnotations.Schema.NotMapped]
        public string CFR_Requester_Unit_Name { get; set; }//14050813

        public DateTime? CFR_Delivery_Date { get; set; }
        public DateTime? CFR_Return_Date { get; set; }
        public string CFR_Delivery_Date_Text { get; set; }
        public string CFR_Return_Date_Text { get; set; }
    }

    public class TM_Educations_CourseFile_Request_ViewModel_Query
    {
        public int CFR_Id { get; set; }
        public string CFR_Crerator_UserId_Fk { get; set; }
        public string CFR_Crerator_UserName { get; set; }
        public DateTime? CFR_Crerate_Date { get; set; }
        public string CFR_File_Ids { get; set; }
        public string CFR_File_Names { get; set; }
        public string CFR_Unit_Supervisor_Id { get; set; }
        public string CFR_Unit_Supervisor_Name { get; set; }
        public int CFR_Storage { get; set; }
        public bool CFR_IsDeleted { get; set; }
        public int CFR_Status { get; set; }
        public string CFR_Description { get; set; }
        public string CFR_SystemNumber { get; set; }
        public long CFR_Requester_Id_Fk { get; set; }
        public string CFR_Requester_Full_Name { get; set; }
        public string CFR_Requester_Unit_Name { get; set; }//14050813
        public DateTime? CFR_Delivery_Date { get; set; }
        public DateTime? CFR_Return_Date { get; set; }
    }


    #endregion
    public class TM_Form_Name_ViewModel_pagging
    {
        public List<TM_Form_Name_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    public class TM_Adver_Gifts_ViewModel_pagging
    {
        public List<TM_Adver_Gifts_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TTM_JobApplicant_Interview_Planning_ViewModel_pagging
    {
        public List<TM_JobApplicant_Interview_Planning_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    //MBTI Test
    public class E_MBTIViewModel2_pagging
    {
        public List<E_MBTIViewModel2> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }


    //Neo Test
    public class E_NTViewModel_pagging
    {
        public List<E_NTViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    //KalaGroups
    public class TM_Product_Category_ViewModel_pagging
    {
        public List<TM_Product_Category_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    #region تحلیل

    public class TM_Problem_Analysis_ViewModel_pagging
    {
        public List<TM_Problem_Analysis_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }





    //ویو مدل اقدام پیشنهادی برای جدول داینامیک
    public class TM_Recommended_Action_ViewModel_Dyn_Table
    {
        [Key]
        public int? RA_Problem_Analysis_Id_Fk { get; set; }
        public string RA_Title { get; set; }
        public string RA_Recommender_Name { get; set; }
    }

    //ویو مدل اقدام پیشنهادی برای جدول داینامیک
    public class TM_Recommended_Action_ViewModel_Dyn_Table_Edit
    {
        [Key]
        public int RA_Problem_Analysis_Id_Fk { get; set; }
        public string RA_Title { get; set; }
        public string RA_Recommender_Name { get; set; }
    }
    public class TM_Recommended_Action_ViewModel
    {
        [Key]
        public int RA_Id { get; set; }
        public int RA_Problem_Analysis_Id_Fk { get; set; }
        public string RA_Title { get; set; }
        public string RA_Recommender_Name { get; set; }
        public string RA_CreatedBy_Fk { get; set; }
        public DateTime? RA_Created_Date { get; set; }
        public bool RA_IsDeleted { get; set; }
    }
    #endregion

    #region  اقدام اصلاحی

    public class TM_Corrective_Action_ViewModel_pagging
    {
        public List<TM_Corrective_Action_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    #endregion



    public class TM_Problem_Analysis_ViewModel
    {
        [Key]
        public int PA_Id { get; set; }
        public int PA_Request_Organizitional_Incident_Id_Fk { get; set; }
        public string PA_Problem_Title { get; set; }
        public string PA_Current_Situation { get; set; }
        public string PA_Possible_Reason { get; set; }
        public int PA_Reason_Type { get; set; }
        public string PA_Final_Recommendation { get; set; }
        public int PA_Status { get; set; }
        public string PA_CreatedBy_FK { get; set; }
        public DateTime? PA_Created_Date { get; set; }
        public bool PA_IsDeleted { get; set; }
        public string PA_Created_FullName { get; set; }
        public int? Act_Status_His { get; set; }
        public string ActHis_Result { get; set; }
        public string Act_User_Worker_History_Full_Name { get; set; }
        public string ActHis_Worker_User_Id_Fk { get; set; }
        public string PA_AI_Analysis { get; set; }
    }

    //ویو مدل تحلیل برای جدول داینامیک 
    public class TM_Problem_Analysis_ViewModel_Dyn_Table
    {
        [Key]
        public int PA_Id { get; set; }
        public int PA_Request_Organizitional_Incident_Id_Fk { get; set; }
        public string PA_Problem_Title { get; set; }
        public string PA_Current_Situation { get; set; }
        public string PA_Possible_Reason { get; set; }
        public int PA_Reason_Type { get; set; }
        public string PA_Final_Recommendation { get; set; }
        public int PA_Status { get; set; }
        public string PA_CreatedBy_FK { get; set; }
        public DateTime? PA_Created_Date { get; set; }
        public bool PA_IsDeleted { get; set; }
        public string PA_Created_FullName { get; set; }
        public string RecommendationsList { get; set; }
        public string PA_AI_Analysis { get; set; }
    }

    public class TM_HR_Psychology_ViewModel
    {
        [Key]
        public int RT_Id { get; set; }
        public DateTime RT_Create_Date { get; set; }
        public string RT_Create_User_Id { get; set; }
        public string RT_Name { get; set; }
        public string RT_Subject { get; set; }
        public string RT_Body { get; set; }
        public string RT_Description { get; set; }
        public int RT_Status { get; set; }
        public int RT_Type { get; set; }
        public DateTime? RT_Date1 { get; set; }
        public string RT_Date1_Text { get; set; }
        public DateTime? RT_Date2 { get; set; }
        public string RT_Date2_Text { get; set; }
        public string RT_Text1 { get; set; }
        public string RT_Text2 { get; set; }
        public int RT_Select1 { get; set; }
        public int RT_Select2 { get; set; }
        public string RT_Saver_FullName { get; set; }
        public bool RT_IsDeleted { get; set; }

    }
    public class TM_HR_Psychology_ViewModel_pagging
    {
        public List<TM_HR_Psychology_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    //Psychology_File
    public class TM_Psychology_File_ViewModel_pagging
    {
        public List<TM_Psychology_File_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Mobile_Employee_ViewModel_pagging
    {
        public List<TM_Mobile_Employee_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_All_Comunicate_With_HR_ViewModel_pagging
    {
        public List<TM_All_Comunicate_With_HR_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_JobApplicant_Evaluation_ViewMdel2_pagging
    {
        public List<TM_JobApplicant_Evaluation_ViewMdel2> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    //Work_Team_IT
    public class TM_Work_Team_IT_ViewModel
    {
        public int WTI_Id { get; set; }
        public string WTIT_User_Id_Fk { get; set; }
        public string WTIT_User_Full_Name { get; set; }
        public DateTime WTIT_Create_Date { get; set; }
        public bool WTIT_Is_Deleted { get; set; }
        public string WTIT_Team_Name { get; set; }
        public string WTIT_Persons_Id_Fk { get; set; }
        public string WTIT_Persons_Names { get; set; }
    }
    public class TM_Work_Team_IT_ViewModel_pagging
    {
        public List<TM_Work_Team_IT_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    //Request_For_IT_Type
    public class TM_Request_For_IT_Type_ViewModel
    {
        public int RFITT_Id { get; set; }
        public string RFITT_User_Id_Fk { get; set; }
        public string RFITT_User_Full_Name { get; set; }
        public DateTime RFITT_Create_Date { get; set; }
        public bool RFITT_Is_Deleted { get; set; }
        public string RFITT_Request_Type { get; set; }
        public int? RFITT_Parent_Request_Type { get; set; }
    }
    public class TM_Request_For_IT_Type_ViewModel_pagging
    {
        public List<TM_Request_For_IT_Type_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    //WorkTeam_RequestType

    public class TM_WorkTeam_RequestType_ViewModel
    {
        public int WTRT_Id { get; set; }
        public DateTime WTRT_Create_Date { get; set; }
        public string WTRT_User_Id_Fk { get; set; }
        public string WTRT_User_Full_Name { get; set; }
        public bool WTRT_Is_Deleted { get; set; }
        public int WTRT_Team_Id_Fk { get; set; }
        public string WTRT_Team_Name { get; set; }
        public int WTRT_RequestType_Id_Fk { get; set; }
        public string WTRT_RequestType_Name { get; set; }
        public int? WTRT_Confirmation { get; set; }
        public string WTRT_Team_Mebmbers_Id_Fk { get; set; }

    }
    public class TM_WorkTeam_RequestType_ViewModel_pagging
    {
        public List<TM_WorkTeam_RequestType_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    #region روش تولید و نوع عملیات حرارتی
    public class TM_Production_Method_ViewModel
    {
        [Key]
        public int PM_Id { get; set; }
        public string PM_Title { get; set; }
        public string PM_User_Id_Fk { get; set; }
        public DateTime? PM_Created_Date { get; set; }
        public bool PM_IsDeleted { get; set; }
        public string PM_Created_FullName { get; set; }
    }
    public class TM_Production_Method_ViewModel_pagging
    {
        public List<TM_Production_Method_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }


    public class TM_Heat_Treatment_Type_ViewModel
    {
        [Key]
        public int HTT_Id { get; set; }
        public string HTT_Title { get; set; }
        public string HTT_User_Id_Fk { get; set; }
        public DateTime? HTT_Created_Date { get; set; }
        public bool HTT_IsDeleted { get; set; }
        public string HTT_Created_FullName { get; set; }
    }

    public class TM_Heat_Treatment_Type_ViewModel_pagging
    {
        public List<TM_Heat_Treatment_Type_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    #endregion

    #region ویو مدل داینامیک روش تولید و عملیات حرارتی
    public class TM_Clue_Production_Method_Dynamic_ViewModel
    {
        //public int CPM_Party_Mian_Id_Fk { get; set; }
        public int CPM_Production_Method_Id_Fk { get; set; }
    }

    public class TM_Clue_Heat_Treatment_Type_Dynamic_ViewModel
    {
        public int CHTT_Heat_Treatment_Type_Id_Fk { get; set; }
        //public int CHTT_Party_Mian_Id_Fk { get; set; }
    }
    #endregion

    #region ویو مدل های جدید سرنخ
    public class TM_Call_Party_Main_ForClueList_ViewModel
    {
        [Key]
        public int Prt_Id { get; set; }
        public int Prt_P_C { get; set; }
        public int Prt_Type { get; set; }
        public int Prt_Gender { get; set; }
        public string Prt_First_Name { get; set; }
        public string Prt_Last_Name { get; set; }
        public string Prt_Company_Name { get; set; }
        public string Prt_Person_NationalID { get; set; }
        public string Prt_Company_NationalID { get; set; }
        public string Prt_Nationality { get; set; }
        public string Prt_Religion { get; set; }
        public string Prt_IDNumber { get; set; }
        public string Prt_IDSerial { get; set; }
        public string Prt_FatherName { get; set; }
        public int Prt_BirthPlace_Id_Fk { get; set; }
        public DateTime? Prt_BirthDate { get; set; }
        public DateTime? Prt_IssuanceDate { get; set; }
        public int Prt_IssuancePlace_Id_Fk { get; set; }
        public string Prt_LastModifier_User_Id_Fk { get; set; }
        public DateTime Prt_LastModificationDate { get; set; }
        public string Prt_Mobile_Tel { get; set; }
        public string Prt_Main_Tel { get; set; }
        public string Prt_Office_Tel { get; set; }
        public string Prt_Factory_Tel { get; set; }
        public string Prt_Internal_Tel { get; set; }
        public string Prt_Fax_Tel { get; set; }
        public string Prt_Email { get; set; }
        public string Prt_WebSite { get; set; }
        public int Prt_Post { get; set; }
        public string Prt_Post_Title { get; set; }
        public int Prt_Last_Status { get; set; }
        public int Prt_Industry_Id_Fk { get; set; }
        public int Prt_Sub_Industry_Id_Fk { get; set; }
        public string Prt_Request_Product_Name { get; set; }
        public string Prt_Request_Product_Type { get; set; }
        public int Prt_Country_Id_Fk { get; set; }
        public int Prt_State_Id_Fk { get; set; }
        public int Prt_City_Id_Fk { get; set; }
        public int Prt_Area_Id_Fk { get; set; }
        public string Prt_PostCode { get; set; }
        public string Prt_Address { get; set; }
        public string Prt_Description { get; set; }
        public string Prt_Creator_User_Id_Fk { get; set; }
        public long Prt_By_User_Id_Fk { get; set; }
        public DateTime? Prt_Create_Date { get; set; }
        public string persons { get; set; }
        public string Campains { get; set; }
        public string tels { get; set; }
        public string Address { get; set; }
        public int? Act_Status_His { get; set; }
        public string ActHis_Result { get; set; }
        public string Act_User_Worker_History_Full_Name { get; set; }
        public string ActHis_Worker_User_Id_Fk { get; set; }
        public string Prt_User_First_Name { get; set; }
        public string Prt_User_Last_Name { get; set; }
        public string Branch_Name { get; set; }
        public string List_Tel { get; set; }
        public string Foll_Expert_Full_Name { get; set; }
        public string Foll_Result { get; set; }
        public int? Foll_Status { get; set; }
        public int? Foll_Area_Code { get; set; }
        public int? Foll_Area_Id { get; set; }
        public int area_id { get; set; }
        public int area_code { get; set; }
        public string expert_id { get; set; }
        public string Prt_Request_Part { get; set; }
        public int mode { get; set; }
        public int ismove { get; set; }
        public string idsarv { get; set; }
        public string HeatTreatmentType { get; set; }
        public string ProductionMethod { get; set; }
    }

    public class TM_Party_Main_ViewModel_For_ClueList
    {
        [Key]
        public int Prt_Id { get; set; }
        public int Prt_P_C { get; set; }
        public int Prt_Type { get; set; }
        public int Prt_Gender { get; set; }
        public string Prt_First_Name { get; set; }
        public string Prt_Last_Name { get; set; }
        public string Prt_Company_Name { get; set; }
        public string Prt_Person_NationalID { get; set; }
        public string Prt_Company_NationalID { get; set; }
        public string Prt_Nationality { get; set; }
        public string Prt_Religion { get; set; }
        public string Prt_IDNumber { get; set; }
        public string Prt_IDSerial { get; set; }
        public string Prt_FatherName { get; set; }
        public int Prt_BirthPlace_Id_Fk { get; set; }
        public DateTime? Prt_BirthDate { get; set; }
        public DateTime? Prt_IssuanceDate { get; set; }
        public int Prt_IssuancePlace_Id_Fk { get; set; }
        public string Prt_LastModifier_User_Id_Fk { get; set; }
        public DateTime Prt_LastModificationDate { get; set; }
        public string Prt_Mobile_Tel { get; set; }
        public string Prt_Main_Tel { get; set; }
        public string Prt_Office_Tel { get; set; }
        public string Prt_Factory_Tel { get; set; }
        public string Prt_Internal_Tel { get; set; }
        public string Prt_Fax_Tel { get; set; }
        public string Prt_Email { get; set; }
        public string Prt_WebSite { get; set; }
        public int Prt_Post { get; set; }
        public string Prt_Post_Title { get; set; }
        public int Prt_Last_Status { get; set; }
        public int Prt_Industry_Id_Fk { get; set; }
        public int Prt_Sub_Industry_Id_Fk { get; set; }
        public string Prt_Request_Product_Name { get; set; }
        public string Prt_Request_Product_Type { get; set; }
        public int Prt_Country_Id_Fk { get; set; }
        public int Prt_State_Id_Fk { get; set; }
        public int Prt_City_Id_Fk { get; set; }
        public int Prt_Area_Id_Fk { get; set; }
        public string Prt_PostCode { get; set; }
        public string Prt_Address { get; set; }
        public string Prt_Description { get; set; }
        public string Prt_Creator_User_Id_Fk { get; set; }
        public long Prt_By_User_Id_Fk { get; set; }
        public DateTime? Prt_Create_Date { get; set; }
        public string persons { get; set; }
        public string Campains { get; set; }
        public string tels { get; set; }
        public string Address { get; set; }
        public int? Act_Status_His { get; set; }
        public string ActHis_Result { get; set; }
        public string Act_User_Worker_History_Full_Name { get; set; }
        public string ActHis_Worker_User_Id_Fk { get; set; }
        //public string Prt_Show_Name { get; set; }  
        public string Prt_User_First_Name { get; set; }
        public string Prt_User_Last_Name { get; set; }

        public string Branch_Name { get; set; }
        public string List_Tel { get; set; }
        public string Foll_Expert_Full_Name { get; set; }
        public string Foll_Result { get; set; }
        public int? Foll_Status { get; set; }
        public int? Foll_Area_Code { get; set; }
        public int? Foll_Area_Id { get; set; }
        public int? Prt_Call_In_Out { get; set; }
        public string Prt_Request_Part { get; set; }

        public string HeatTreatmentType { get; set; }
        public string ProductionMethod { get; set; }

    }

    public class Party_ListOfAddress2_ViewModel
    {
        public int? Address_Type_Id_Fk { get; set; }
        public string Address_Type { get; set; }
        public string Address_Text { get; set; }
        public int? Country_Id_Fk { get; set; }
        public string Country_Name { get; set; }
        public int? State_Id_Fk { get; set; }
        public string State_Name { get; set; }
        public int? City_Id_Fk { get; set; }
        public string City_Name { get; set; }
        public int? Area_Id_Fk { get; set; }
        public string Area_Name { get; set; }
        public string PostCode { get; set; }
        public int? Industrial_Park_Id_Fk { get; set; }
        public string Industrial_Park_Name { get; set; }
    }

    public class Party_ListOfAddress_ViewModel
    {
        public int PA_Id { get; set; }
        public int PA_Party_Id_Fk { get; set; }
        public string PA_Address_Type { get; set; }
        public string PAT_Title { get; set; }
        public string PA_Address_Text { get; set; }
        public string PA_Creator_User_Id_Fk { get; set; }
        public DateTime PA_Create_Date { get; set; }
        public int PA_FormCode { get; set; }
        public int? PA_Country_Id_Fk { get; set; }
        public string Country_Name { get; set; }
        public int? PA_State_Id_Fk { get; set; }
        public string State_Name { get; set; }
        public int? PA_City_Id_Fk { get; set; }
        public string City_Name { get; set; }
        public int? PA_Area_Id_Fk { get; set; }
        public string Area_Name { get; set; }
        public string PostCode { get; set; }
        public int? PA_Industrial_Park_Id_Fk { get; set; }
        public string Industrial_Park_Name { get; set; }
    }
    #endregion
    public class TM_CarModel_ViewModel_pagging
    {
        public List<TM_CarModel_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Car_ViewModel2_pagging
    {
        public List<TM_Car_ViewModel2> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    #region درخواست های واحد نرم افزار

    public class TM_Request_From_Software_Department_ViewModel
    {
        [Key]
        public int RFSD_Id { get; set; }
        public DateTime RFSD_Create_Date { get; set; }
        public string RFSD_User_Id_Fk { get; set; }
        public int RFSD_dep_Id_Fk { get; set; }
        public string RFSD_Subject { get; set; }
        public string RFSD_Body { get; set; }
        public string RFSD_Type_Id { get; set; }
        public string RFSD_Type_Text { get; set; }
        public int RFSD_For_Dep_Id { get; set; }
        public string User_Full_Name { get; set; }
        public string Creator_Full_Name { get; set; }
        public string RFSD_Create_Date_Text { get; set; }
        public int RFSD_No { get; set; }
        public int RFSD_Status { get; set; }
        public string RFSD_Creator_User_Id_Fk { get; set; }
        public string RFSD_Creator_User_Text_Fk { get; set; }
        public string RFSD_Status_Reason { get; set; }
        public int? Act_Status_His { get; set; }
        public string ActHis_Result { get; set; }
        public string Act_User_Worker_History_Full_Name { get; set; }
        public string ActHis_Worker_User_Id_Fk { get; set; }
        public long? RFSD_Reward { get; set; }
        public int RFSD_Sussestion_Criticism_Type { get; set; }
        public bool RFSD_IsDeleted { get; set; }
        public string RFSD_Software_Technical_Review_Result { get; set; }
        public int? RFSD_Priority { get; set; }
        public int? RFSD_Owner_Id_Fk { get; set; }
        public string RFSD_Owner_Name { get; set; }

        public string RFSD_Goal { get; set; }
    }
    public class TM_Request_From_Software_Department_ViewModel_Pagging
    {
        public List<TM_Request_From_Software_Department_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    #endregion
    public class TM_Request_For_IT_ViewModel_pagging
    {
        public List<TM_Request_For_IT_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Request_For_IT_Attachments_Query_ViewModel

    {
        public List<TM_Request_For_IT_Attachments_Query> TM_Request_For_IT_Attachments_Query_All { get; set; }

    }
    public class TM_Adver_BasicSiteInfo_ViewModel
    {
        [Key]
        public int AD_Id { get; set; }
        public DateTime AD_Create_Date { get; set; }
        public string AD_FK_Create_User_Id { get; set; }
        public string AD_Domain { get; set; }
        public string AD_Name { get; set; }
        public string AD_Description { get; set; }
        public string AD_Create_User { get; set; }
        public bool AD_IsDeleted { get; set; }

    }
    public class TM_Adver_BasicSiteInfo_pagging
    {
        public List<TM_Adver_BasicSiteInfo_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Request_For_IT_ViewModel
    {
        public int RFIT_Id { get; set; }
        public DateTime RFIT_Create_Date { get; set; }
        public string RFIT_User_Id_Fk { get; set; }
        public string RFIT_User_Full_Name { get; set; }
        public bool RFIT_IsDeleted { get; set; }
        public int? RFIT_Part_Id_Fk { get; set; }
        public string RFIT_Part_Name { get; set; }
        public string RFIT_Location { get; set; }
        public int RFIT_Status { get; set; }
        public string RFIT_Answer_User_Id_Fk { get; set; }
        public string RFIT_Answer_User_Full_Name { get; set; }
        public DateTime? RFIT_Answer_Date { get; set; }
        public int RFIT_Request_Type_Id_Fk { get; set; }
        public string RFIT_Request_Type_Name { get; set; }
        public string RFIT_WorkTeam_Name { get; set; }
        public int? RFIT_Confrimation_Id_Fk { get; set; }
        public int? Act_Status_His { get; set; }
        public string ActHis_Result { get; set; }
        public string ActHis_Worker_User_Id_Fk { get; set; }
        public string ActHis_Full_Name { get; set; }
        public int? RFIT_Opinion { get; set; }
        public int? RFIT_Moral_Opinion { get; set; }
    }
    //Customer_Validation
    public class TM_Customer_Validation_ViewModel_pagging
    {
        public List<TM_Customer_Validation_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Clue_Site_ViewModel
    {
        public int CS_Id { get; set; }
        public string CS_Domain { get; set; }
        public string CS_Page { get; set; }
        public int? CS_Basic_Form_Fk { get; set; }
        public DateTime? CS_Create_Date { get; set; }

        public string CS_FirstName { get; set; }
        public string CS_LastName { get; set; }

        public string CS_Create_User_FK { get; set; }
        public string CS_Tel_Number { get; set; }
        public string CS_Status_Check { get; set; }
        public string CS_Email { get; set; }

        public string CS_Job_Name { get; set; }
        public int? CS_Acadamic_Degree { get; set; }

        public string CS_Requested_Course_Name { get; set; }
        public int? CS_Course_Id_Fk { get; set; }

        public string CS_How_Meet { get; set; }
        public string CS_Requested_Description { get; set; }

        public string CS_Requested_Product { get; set; }

        public string usr_FullName { get; set; }

        public int? Act_Status_His { get; set; }
        public string ActHis_Result { get; set; }
        public string Act_User_Worker_History_Full_Name { get; set; }

        public bool? CS_IsDeleted { get; set; }
    }

    public class TM_Clue_Site_ViewModel_pagging
    {
        public List<TM_Clue_Site_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    //ویو مدل ذی نفع
    public class Protest_Issues_Stakeholder_ViewModel
    {
        [Key]
        public string PISH_Part { get; set; }
        public string PISH_User { get; set; }
        public string PISH_Description { get; set; }
        public decimal? PISH_Damage_Amount { get; set; }
        public decimal? PISH_Damage_Percentage { get; set; }
    }
    #region مدیریت پروژه

    //ویو مدل اصلی مدیریت پروژه
    public class TM_Project_Management_ViewModel
    {
        [Key]
        public int PM_Id { get; set; }
        public string PM_Code { get; set; }
        public int PM_Type { get; set; }
        public string PM_Project_Title { get; set; }
        public string PM_Project_Manager_Id_Fk { get; set; }
        public string PM_ProjectManager_FullName { get; set; }
        public decimal PM_Progress_Percentage { get; set; }
        public string PM_Contract_Number { get; set; }
        public string PM_Pro_Keyword { get; set; }
        public string PM_Description { get; set; }
        public int PM_Status { get; set; }
        public int? PM_Company_Id_Fk { get; set; }
        public string PM_User_Id_Fk { get; set; }
        public DateTime? PM_Created_Date { get; set; }
        public DateTime? PM_Difinition_Date { get; set; }
        public bool PM_IsDeleted { get; set; }
        public string PM_Created_FullName { get; set; }
        public string PM_Difinition_Date_Text { get; set; }
        public string PM_Project_Description { get; set; }
    }



    //ویو مدل اصلی مدیریت پروژه
    public class TM_Project_Management_ViewModel_Query
    {
        [Key]
        public int PM_Id { get; set; }
        public string PM_Code { get; set; }
        public int PM_Type { get; set; }
        public string PM_Project_Title { get; set; }
        public string PM_Project_Manager_Id_Fk { get; set; }
        public string PM_ProjectManager_FullName { get; set; }
        public decimal PM_Progress_Percentage { get; set; }
        public string PM_Contract_Number { get; set; }
        public string PM_Pro_Keyword { get; set; }
        public string PM_Description { get; set; }
        public int PM_Status { get; set; }
        public int? PM_Company_Id_Fk { get; set; }
        public string PM_User_Id_Fk { get; set; }
        public DateTime? PM_Created_Date { get; set; }
        public DateTime? PM_Difinition_Date { get; set; }
        public bool PM_IsDeleted { get; set; }
        public string PM_Created_FullName { get; set; }
        public string PM_Project_Description { get; set; }
    }

    public class TM_Project_Management_ViewModel_pagging
    {
        public List<TM_Project_Management_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }


    public class TM_Project_Management_Attachments_List_Query_ViewModel

    {
        public List<TM_Project_Management_Attachments_Query> TM_Project_Management_Attachments_List_Query_All { get; set; }

    }


    //ویو مدل گزارشات
    public class TM_Project_Reports_ViewModel

    {
        [Key]
        public int PR_Id { get; set; }
        public int PR_Project_Management_Id_Fk { get; set; }
        public string PR_Title { get; set; }
        public string PR_User_Id_Fk { get; set; }
        public DateTime? PR_Created_Date { get; set; }
        public bool PR_IsDeleted { get; set; }
        public string PR_Created_FullName { get; set; }
        public int? PR_Company_Id_Fk { get; set; }
    }
    //ویو مدل خروجی اکسل سوابق ویرایش
    public class Excell_Lead_EditHistory
    {
        public int Prt_Id { get; set; }
        public string Prt_Show_Name { get; set; }
        public DateTime Ah_CreateDate { get; set; }
        public string Ah_Creator_User_Id_Fk { get; set; }
        public string UserFullName { get; set; }
        public int? Ah_Form_Id_FK { get; set; }
        public int Ah_Record_Id_FK { get; set; }
        public string Ah_Comment { get; set; }
        public string Prt_User_Full_Name { get; set; }
        public DateTime? Prt_Create_Date { get; set; }
    }
    #endregion

    public class TM_Request_Cheque_No_Action_ViewModel_pagging
    {
        public List<TM_Request_Cheque_No_Action_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Educations_Course_Request_ViewModel_pagging
    {
        public List<TM_Educations_Course_Request_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Car_ViewModel_pagging
    {
        public List<TM_Car_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Talented_Personnel_pagging
    {
        public List<TM_Talented_Personnel_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Request_Employee_Skills_ViewModel
    {
        [Key]
        public int Merit_Id { get; set; }
        public DateTime Merit_Create_Date { get; set; }
        public string Merit_User_Id_Fk { get; set; }
        public string UserName { get; set; }
        public string Merit_From_User_Id_Fk { get; set; }
        public string FromUserName { get; set; }
        public string Merit_User_Post { get; set; }
        public int Merit_Reason { get; set; }
        public string Merit_Body { get; set; }
        public string Merit_Desc { get; set; }
        public int Merit_Status { get; set; }
        public string Merit_Result { get; set; }
        public bool Merit_Deleted { get; set; }
    }
    public class TM_Request_Skill_For_Employee_ViewModel

    {
        [Key]
        public int Merit_Id { get; set; }
        public DateTime Merit_Create_Date { get; set; }
        public string Merit_User_Id_Fk { get; set; }
        public string Merit_From_User_Id_Fk { get; set; }
        public string Merit_User_Post { get; set; }
        public int Merit_Reason { get; set; }
        public string Merit_Body { get; set; }
        public string Merit_Desc { get; set; }
        public int Merit_Status { get; set; }
        public string Merit_Result { get; set; }
        public bool Merit_Deleted { get; set; }
        public string Merit_Creator_User_Fullname { get; set; }
        public string Merit_From_User_Fullname { get; set; }
    }

    public class TM_Request_Skill_For_Employee_pagging
    {
        public List<TM_Request_Skill_For_Employee_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Tasks_Pagging
    {
        public List<TM_Tasks_ViewModel> pagginglists { get; set; } = new List<TM_Tasks_ViewModel>();
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages { get; set; }
    }
    public class TM_Introduction_Force_pagging
    {
        public List<TM_Introduction_Force_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Request_WebSite_pagging
    {
        public List<TM_Request_WebSite_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Legal_Contract_Archive_pagging
    {
        public List<TM_Legal_Contract_Archive_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Legal_Contract_ViewModel
    {
        [Key]
        public int LegalC_Id { get; set; }
        public string LegalC_Name { get; set; }
        public string LegalC_Text { get; set; }
        public string LegalC_HtmlText { get; set; }
        public string LegalC_User_Id_Fk { get; set; }
        public string UserFullName { get; set; }
        public DateTime LegalC_Date { get; set; }
        public string LegalC_Departments_Id { get; set; }
        public string LegalC_Departments_Text { get; set; }
        public string LegalC_Subject_Description { get; set; }
        public int LegalC_Number { get; set; }
        public int LegalC_Index { get; set; }
        [NotMapped]
        public string LegalC_Description { get; set; }
        [NotMapped]
        public string SelectedItems { get; set; }
    }

    public class TM_Legal_Contract_pagging
    {
        public List<TM_Legal_Contract_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Adver_Social_Content_pagging
    {
        public List<TM_Adver_Social_Content_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_HR_Accident_Events2_ViewModel
    {
        [Key]
        public int Merit_Id { get; set; }
        public DateTime Merit_Create_Date { get; set; }
        public string Merit_User_Id_Fk { get; set; }
        public string UserName { get; set; }
        //public string Merit_From_User_Id_Fk { get; set; }
        public long? Merit_From_User_Id_Fk { get; set; }
        public string FromUserName { get; set; }
        public string Merit_User_Post { get; set; }
        public int Merit_Reason { get; set; }
        public string Merit_Body { get; set; }
        public string Merit_Desc { get; set; }
        public int Merit_Status { get; set; }
        public string Merit_Result { get; set; }
        public string Aacc_Accident_Name { get; set; }
        public string Merit_Accident_Place { get; set; }
        public string Merit_Corrective_Measures { get; set; }
        public DateTime? Merit_Event_Date { get; set; }
        public string Merit_Event_Date_Text { get; set; }
        public bool Merit_Deleted { get; set; }

    }
    public class TM_HR_Accident_Events2_ViewModel_pagging
    {
        public List<TM_HR_Accident_Events2_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_HR_Accident_Events3_ViewModel
    {
        [Key]
        public int Merit_Id { get; set; }
        public DateTime Merit_Create_Date { get; set; }
        public string Merit_User_Id_Fk { get; set; }
        public string UserName { get; set; }
        //public string Merit_From_User_Id_Fk { get; set; }
        public long? Merit_From_User_Id_Fk { get; set; }
        public string FromUserName { get; set; }
        public string Merit_User_Post { get; set; }
        public int Merit_Reason { get; set; }
        public string Merit_Body { get; set; }
        public string Merit_Desc { get; set; }
        public int Merit_Status { get; set; }
        public string Merit_Result { get; set; }
        public string Aacc_Accident_Name { get; set; }
        public string Merit_Accident_Place { get; set; }
        public string Merit_Corrective_Measures { get; set; }
        public DateTime? Merit_Event_Date { get; set; }
        public string Merit_Event_Date_Text { get; set; }
        public bool Merit_Deleted { get; set; }

    }
    public class TM_HR_Accident_Events3_ViewModel_pagging
    {
        public List<TM_HR_Accident_Events3_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_AllExpert_ViewModel_pagging
    {
        public List<TM_AllExpert_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_All_Risk_Identification_ViewModel_pagging
    {
        public List<TM_All_Risk_Identification_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Improgress_Projects_Systems_Methods_ViewModel_pagging
    {
        public List<TM_Improgress_Projects_Systems_Methods_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_PartSetting_Shape_ViewModel_pagging
    {
        public List<TM_PartSetting_Shape_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_PartSetting_Material_ViewModel_pagging
    {
        public List<TM_PartSetting_Material_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_PartSetting_Grade_ViewModel_pagging
    {
        public List<TM_PartSetting_Grade_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_PartSetting_Steel_ViewModel_pagging
    {
        public List<TM_PartSetting_Steel_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_PartSetting_Surface_ViewModel_pagging
    {
        public List<TM_PartSetting_Surface_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_PartSetting_Maker_ViewModel_pagging
    {
        public List<TM_PartSetting_Maker_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_PartSetting_Size_ViewModel_pagging
    {
        public List<TM_PartSetting_Size_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_PartSetting_Grade_Steel_ViewModel_pagging
    {
        public List<TM_PartSetting_Grade_Steel_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    #region  اقدام اصلاحی
    public class TM_Corrective_Action_ViewModel
    {
        [Key]
        public int CA_Id { get; set; }
        public int CA_Request_Organizitional_Incident_Id_Fk { get; set; }
        public int CA_Problem_Analysis_Id_Fk { get; set; }
        public string CA_Subject { get; set; }
        public int CA_Action_Type { get; set; }
        public string CA_Action_Description { get; set; }
        public string CA_Potential_Risks { get; set; }
        public string CA_Expected_Output { get; set; }
        public string CA_Owner_User_Id_Fk { get; set; }
        public int CA_Status { get; set; }
        public int? CA_Part_Id_Fk { get; set; }
        public string CA_CreatedBy_FK { get; set; }
        public DateTime? CA_Created_Date { get; set; }
        public bool CA_IsDeleted { get; set; }
        public string CA_Created_FullName { get; set; }
        public string CA_Owner_User_FullName { get; set; }
        public string CA_PartName { get; set; }
        public string CA_Final_Result { get; set; }
    }
    #endregion

    //ویو مدل عارضه
    public class TM_Request_Organizitional_Incident_ViewModel
    {
        [Key]
        public int ROI_Id { get; set; }
        public string ROI_Subject { get; set; }
        public string ROI_Body { get; set; }
        public int? ROI_Part_Id_Fk { get; set; }
        public int? ROI_Company_Id_Fk { get; set; }
        public int? ROI_Target_Part_Id_Fk { get; set; }
        public int? ROI_Target_Company_Id_Fk { get; set; }
        public string ROI_Target_Party_Id_Fk { get; set; }
        public int ROI_Status { get; set; }
        public int ROI_Number { get; set; }
        public string ROI_FollowUp_Agent_Id_Fk { get; set; }
        public string ROI_Expert_Analysis { get; set; }
        public string ROI_AI_Analysis { get; set; }
        public string ROI_Action_Description { get; set; }
        public string ROI_Issue_Description { get; set; }

        public string ROI_Issue_Effect_Id_Fk { get; set; }
        public string ROI_Issue_Effect_Name { get; set; }

        public string ROI_Issue_Reason { get; set; }
        public string ROI_Improvment_Sug { get; set; }

        public string ROI_Sug_Benefits_Id_Fk { get; set; }
        public string ROI_Sug_Benefits_Name { get; set; }

        public string ROI_Description { get; set; }
        public string ROI_CreatedBy_FK { get; set; }
        public DateTime? ROI_Created_Date { get; set; }
        public bool ROI_IsDeleted { get; set; }
        public string ROI_Created_FullName { get; set; }
        public string ROI_PartName { get; set; }
        public string ROI_CompanyName { get; set; }
        public string ROI_Target_Party_FullName { get; set; }
        public string ROI_Target_PartName { get; set; }
        public string ROI_Target_CompanyName { get; set; }
        public string ROI_Agent_FullName { get; set; }
        public int? Act_Status_His { get; set; }
        public string ActHis_Result { get; set; }
        public string Act_User_Worker_History_Full_Name { get; set; }
        public string ActHis_Worker_User_Id_Fk { get; set; }
        public int? ROI_Part_Type { get; set; }
    }


    //ویو مدل داشبورد عارضه
    public class TM_Request_Organizitional_Incident_ViewModel_Dashbord
    {
        [Key]
        public int ROI_Id { get; set; }
        public string ROI_Subject { get; set; }
        public string ROI_Body { get; set; }
        public int? ROI_Part_Id_Fk { get; set; }
        public int? ROI_Company_Id_Fk { get; set; }
        public int? ROI_Target_Part_Id_Fk { get; set; }
        public int? ROI_Target_Company_Id_Fk { get; set; }
        public string ROI_Target_Party_Id_Fk { get; set; }
        public int ROI_Status { get; set; }
        public int ROI_Number { get; set; }
        public string ROI_FollowUp_Agent_Id_Fk { get; set; }
        public string ROI_Expert_Analysis { get; set; }
        public string ROI_AI_Analysis { get; set; }
        public string ROI_Action_Description { get; set; }
        public string ROI_Issue_Description { get; set; }
        public string ROI_Issue_Effect_Id_Fk { get; set; }
        public string ROI_Issue_Reason { get; set; }
        public string ROI_Improvment_Sug { get; set; }
        public string ROI_Sug_Benefits_Id_Fk { get; set; }
        public string ROI_Description { get; set; }
        public string ROI_CreatedBy_FK { get; set; }
        public DateTime? ROI_Created_Date { get; set; }
        public bool ROI_IsDeleted { get; set; }
        public string ROI_Created_FullName { get; set; }
        public string ROI_PartName { get; set; }
        public string ROI_CompanyName { get; set; }
        public string ROI_Target_Party_FullName { get; set; }
        public string ROI_Target_PartName { get; set; }
        public string ROI_Target_CompanyName { get; set; }
        public string ROI_Agent_FullName { get; set; }
        public string ROI_Issue_Effect_Name { get; set; }
        public string ROI_Sug_Benefits_Name { get; set; }
        public string Final_Result { get; set; }
        //public string Current_Situation { get; set; }
        //public string Action_Description { get; set; }
    }
    //OrderTemp Excel 
    //public class OrderTempExcelViewModel
    //{
    //    //ردیف
    //    public int FQH_Id { get; set; }

    //    //ثبت کننده
    //    public string FQH_User_Id_Fk { get; set; }

    //    //سرنخ یا مشتری دارای اطلاعات
    //    public int FQH_Type { get; set; }

    //    //تاریخ پیش فاکتور
    //    public DateTime FQH_Create_Date { get; set; }

    //    //نام مشتری
    //    public string FQH_Customer_No { get; set; }
    //    public string FQH_Customer_Name { get; set; }

    //    //نام کارشناس فروش
    //    public string FQH_Sale_User_Id_Fk { get; set; }
    //    public string SellerExpertName { get; set; }

    //    //شماره پیش فاکتور
    //    public long? FQH_Number_Rah { get; set; }

    //    //کد محصول
    //    public string FQD_Product_Code { get; set; }

    //    //واحد سنجش
    //    public string FQD_Product_Unit { get; set; }

    //    //مقدار
    //    public double? FQD_Product_Amont { get; set; }

    //    //فی
    //    public long? FQD_Product_Price { get; set; } //نوعش چک شه

    //    //مبلغ
    //    public long? FQD_Total_Price { get; set; } // نوعش چک شه

    //    //مدت تسویه 
    //    public string FQH_How_Pay { get; set; }

    //    //حوزه فروش
    //    public int FQH_Tax_Status { get; set; }

    //    //انبار
    //    public string FQH_Phone { get; set; }

    //    //توضیحات آیتم
    //    public string FQD_Desc { get; set; }


    //}
    public class OrderTempExcelViewModel
    {
        //ردیف
        public int FQH_Id { get; set; }

        //ثبت کننده
        public string FQH_User_Id_Fk { get; set; }

        //سرنخ یا مشتری دارای اطلاعات
        public int FQH_Type { get; set; }

        //تاریخ پیش فاکتور
        public DateTime FQH_Create_Date { get; set; }

        //نام مشتری
        public string FQH_Customer_No { get; set; }
        public string FQH_Customer_Name { get; set; }

        //نام کارشناس فروش
        public string FQH_Sale_User_Id_Fk { get; set; }
        public string SellerExpertName { get; set; }

        //شماره پیش فاکتور
        public long? FQH_Number_Rah { get; set; }

        //کد محصول
        public string FQD_Product_Code { get; set; }

        //واحد سنجش
        public string FQD_Product_Unit { get; set; }

        //مقدار
        public double? FQD_Product_Amont { get; set; }

        //فی
        public long? FQD_Product_Price { get; set; } //نوعش چک شه

        //مبلغ
        public long? FQD_Total_Price { get; set; } // نوعش چک شه

        //مدت تسویه 
        public string FQH_How_Pay { get; set; }

        //حوزه فروش
        public int FQH_Tax_Status { get; set; }

        //انبار
        //public string FQH_Phone { get; set; }
        public string FQD_Store { get; set; }

        //توضیحات آیتم
        public string FQD_Desc { get; set; }


    }
    public class TM_Tasks_ViewModel_pagging
    {
        public List<TM_Tasks_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_System_Method_Setting_ViewModel
    {
        [Key]
        public int SMS_Id { get; set; }
        public string SMS_Expert_User_Id_Fk { get; set; }
        public string ExpertName { get; set; }
        public DateTime? SMS_CreateDate { get; set; }
        public string SMS_Create_User_Id_FK { get; set; }
        public string User_FullName { get; set; }
        public bool SMS_IsDeleted { get; set; }
    }
    public class TM_System_Method_Setting_ViewModel_pagging
    {
        public List<TM_System_Method_Setting_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Adver_Social_LinkedIn_ViewModel
    {
        [Key]
        public int RT_Id { get; set; }
        public DateTime RT_Create_Date { get; set; }
        public string RT_Create_User_Id { get; set; }
        public string RT_Name { get; set; }
        public string RT_Subject { get; set; }
        public string RT_Body { get; set; }
        public string RT_Description { get; set; }
        public int RT_Status { get; set; }
        public int RT_Type { get; set; }
        public DateTime? RT_Date1 { get; set; }
        public string RT_Date1_Text { get; set; }
        public DateTime? RT_Date2 { get; set; }
        public string RT_Date2_Text { get; set; }
        public string RT_Text1 { get; set; }
        public string RT_Text2 { get; set; }
        public int RT_Select1 { get; set; }
        public int RT_Select2 { get; set; }
        public string RT_Saver_FullName { get; set; }
        public bool RT_IsDeleted { get; set; }

    }
    public class TM_Adver_Social_LinkedIn_ViewModel_pagging
    {
        public List<TM_Adver_Social_LinkedIn_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_NeedyType_ViewModel
    {
        [Key]
        public int Type_ID { get; set; }
        public string Type_Name { get; set; }
        public DateTime Type_CreateDate { get; set; }
        public string Type_Creator_User_Id_Fk { get; set; }
        public string Type_User_FullName { get; set; }
        public bool Type_IsDeleted { get; set; }
    }
    public class TM_NeedyType_ViewModel_pagging
    {
        public List<TM_NeedyType_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_All_Setting_Base_ViewModel
    {
        [Key]
        public int Set_ID { get; set; }
        public string Set_Name { get; set; }
        public string Set_Desc { get; set; }
        public DateTime Set_CreateDate { get; set; }
        public string Set_Creator_User_Id_Fk { get; set; }
        public string Set_User_FullName { get; set; }
        public bool Set_IsDeleted { get; set; }
    }
    public class TM_All_Setting_Base_ViewModel_pagging
    {
        public List<TM_All_Setting_Base_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Request_Graphics_ViewModel
    {
        [Key]
        public int RGV_Id { get; set; }
        public DateTime RGV_Create_Date { get; set; }
        public string RGV_User_Id_Fk { get; set; }
        public string RGV_Subject { get; set; }
        public string RGV_Senario { get; set; }
        public string RGV_Parts { get; set; }
        public string RGV_Meaning { get; set; }
        public string RGV_Desc { get; set; }
        public int RGV_Status { get; set; }
        public string QRY_Requester_FullName { get; set; }
        public int RGV_Number_Day_Delivery { get; set; }
        public DateTime? RGV_Date_Delivery { get; set; }
        public string RGV_Date_Delivery_Text { get; set; }
        public DateTime? RGV_Needed_Date { get; set; }
        public string RGV_Needed_Date_Text { get; set; }
        public int RGV_Delivery_Channel { get; set; }
        public string RGV_Worker_ID { get; set; }
        public string RGV_Worker_Name { get; set; }
        public string RGV_Result_Review { get; set; }
        public bool RGV_IsDeleted { get; set; }
        public string RGV_Score { get; set; }
        public string RGV_Opinion { get; set; }
        public string RGV_Opinion_Moral { get; set; }
        public int? RGV_Type { get; set; }
        public string RGV_Print_Expert_ID { get; set; }
        public string RGV_Print_Expert_Name { get; set; }

        public int? Act_Status_His { get; set; }
        public string ActHis_Result { get; set; }
        public string Act_User_Worker_History_Full_Name { get; set; }
    }

    //Tel_QC_Attachments
    public class TM_Tel_QC_Attachments_List_Query_ViewModel

    {
        public List<TM_Tel_QC_Attachments_Query> TM_Tel_QC_Attachments_List_Query_All { get; set; }

    }
    public class TM_Protest_Issues_ViewModel_Excel
    {
        [Key]
        public int PI_Id { get; set; }
        public int PI_Protested_Id_FK { get; set; }
        public string PI_IssueTypeId_FK { get; set; }
        public string Pro_Customer_FullName { get; set; }
        public string PI_IssueTypeText { get; set; }
        public string PI_Title { get; set; }
        public string PI_Description { get; set; }
        public string PI_AdditionalNotes { get; set; }
        public string PI_CorectiveActions { get; set; }
        public int PI_Status { get; set; }
        public string PI_ReasonId_FK { get; set; }
        public string PI_ReasonText { get; set; }
        public DateTime? PI_CreateDate { get; set; }
        public DateTime? PI_ReviewDate { get; set; }
        public string PI_ReviewDate_Text { get; set; }
        public string PI_ReviewComment { get; set; }
        public string PI_Create_User_Id_FK { get; set; }
        public string PI_Create_User_FullName { get; set; }
        public int PI_Create_Part_Id_FK { get; set; }
        public string PI_Create_Part_Name { get; set; }
        public bool PI_IsDeleted { get; set; }
        public string Orders { get; set; }
        //public string Units { get; set; }
        public string PISH_Part { get; set; }

        public string PISH_User { get; set; }

        public decimal? PISH_Damage_Amount { get; set; }

        public decimal? PISH_Damage_Percentage { get; set; }

        public string PISH_Description { get; set; }
    }
    public class EnergyProfitShareItem
    {
        public int Id { get; set; }

        public long ProfitShare { get; set; }
    }
    //Pagging پیش فاکتور های ثبت شده
    public class Temp_Fast_Qutation_Header_ViewModel_pagging
    {
        public List<Temp_Fast_Qutation_Header_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_AllCompany_ViewModel2
    {
        [Key]
        public int Company_ID { get; set; }
        public string Company_Name { get; set; }
        public DateTime Company_CreateDate { get; set; }
        public string Company_Creator_User_Id_Fk { get; set; }
        public string Company_User_FullName { get; set; }
        public int Chart_Id_FK { get; set; }
        public bool Company_IsCeo { get; set; }
        public bool Company_IsBoardOfDirectors { get; set; }
    }
    public class TM_AllBranch_ViewModel2
    {
        [Key]
        public int Branch_ID { get; set; }
        public string Branch_Name { get; set; }
        public int Company_Id_FK { get; set; }
        public string Company_Name { get; set; }
        public int? Parent_Id_FK { get; set; }
        public string ParentBranch_Name { get; set; }
        public DateTime Branch_CreateDate { get; set; }
        public string Branch_Creator_User_Id_Fk { get; set; }
        public string Branch_User_FullName { get; set; }
        public int Chart_Id_FK { get; set; }
        public int? Branch_City_Id_Fk { get; set; }
        public string City_Name { get; set; }
    }
    public class TM_AllOffice_ViewModel2
    {
        [Key]
        public int Office_ID { get; set; }
        public string Office_Name { get; set; }
        public int Branch_Id_FK { get; set; }
        public string Branch_Name { get; set; }
        public int Company_Id_FK { get; set; }
        public string Company_Name { get; set; }
        public int? Parent_Id_FK { get; set; }
        public string ParentOffice_Name { get; set; }
        public DateTime Office_CreateDate { get; set; }
        public string Office_Creator_User_Id_Fk { get; set; }
        public string Office_User_FullName { get; set; }
        public int Chart_Id_FK { get; set; }
    }
    public class TM_AllPart_ViewModel2
    {
        [Key]
        public int Part_ID { get; set; }
        public string Part_Name { get; set; }
        public int Office_Id_FK { get; set; }
        public string Office_Name { get; set; }
        public int Branch_Id_FK { get; set; }
        public string Branch_Name { get; set; }
        public int Company_Id_FK { get; set; }
        public string Company_Name { get; set; }
        public int? Parent_Id_FK { get; set; }
        public string ParentPart_Name { get; set; }
        public DateTime Part_CreateDate { get; set; }
        public string Part_Creator_User_Id_Fk { get; set; }
        public string Part_User_FullName { get; set; }
        public int Chart_Id_FK { get; set; }
    }
    public class TM_AllPost_ViewModel2
    {
        [Key]
        public int Post_ID { get; set; }
        public string Post_Name { get; set; }
        public int Part_Id_FK { get; set; }
        public string Part_Name { get; set; }
        public int Office_Id_FK { get; set; }
        public string Office_Name { get; set; }
        public int Branch_Id_FK { get; set; }
        public string Branch_Name { get; set; }
        public int Company_Id_FK { get; set; }
        public string Company_Name { get; set; }
        public int? Parent_Id_FK { get; set; }
        public string ParentPost_Name { get; set; }
        public DateTime Post_CreateDate { get; set; }
        public string Post_Creator_User_Id_Fk { get; set; }
        public string Post_User_FullName { get; set; }
        public int Chart_Id_FK { get; set; }
    }
    public class TM_AllJobs_ViewModel3
    {
        [Key]
        public int Job_ID { get; set; }
        public string Job_Title { get; set; }
        public int Part_Id_Fk { get; set; }
        public string Part_Name { get; set; }
        public int Office_Id_FK { get; set; }
        public string Office_Name { get; set; }
        public int Branch_Id_Fk { get; set; }
        public string Branch_Name { get; set; }
        public int Company_Id_Fk { get; set; }
        public string Company_Name { get; set; }
        public int Post_Id_Fk { get; set; }
        public string Post_Name { get; set; }
        public int? Parent_Id_FK { get; set; }
        public string ParentJob_Name { get; set; }
        public string Job_Full_Name { get; set; }
        public DateTime Job_CreateDate { get; set; }
        public string Job_Creator_User_Id_Fk { get; set; }
        public string Job_User_FullName { get; set; }
        public bool Job_IsHeader { get; set; }
    }
    //ویو مدل نمایش سرنخ های زیر گروه
    public class Subordinate_Clues_Dashboard
    {
        [Key]
        public int Prt_Id { get; set; }
        public int Prt_P_C { get; set; }
        public int Prt_Gender { get; set; }
        public string Prt_First_Name { get; set; }
        public string Prt_Last_Name { get; set; }
        public string Prt_Company_Name { get; set; }
        public string Prt_Show_NationalID { get; set; }
        public string Prt_Main_Tel { get; set; }
        public int Prt_Last_Status { get; set; }
        public int Prt_Industry_Id_Fk { get; set; }
        public int Prt_Sub_Industry_Id_Fk { get; set; }
        public string Prt_Request_Product_Name { get; set; }
        public int Prt_State_Id_Fk { get; set; }
        public DateTime? Prt_Create_Date { get; set; }
        public string Foll_Result { get; set; }
        public int? Foll_Status { get; set; }
        public int? Prt_Call_In_Out { get; set; }
        public string Prt_Request_Part { get; set; }
        public string IndustryName { get; set; }
        public string Prt_ListCampaign { get; set; }
        public string State_Name { get; set; }
        public DateTime? CFU_Date { get; set; }
        public string FollowerFullName { get; set; }
    }
    public class Dashboard_Customer_Info_ViewModel
    {
        [Key]
        public int? TotalCustomers { get; set; }
        public int? ActiveCustomers { get; set; }
        public int? InactiveCustomers { get; set; }
    }
    //ویو مدل نمایش سرنخ های ثبت شده زیر گزوه
    public class Subordinate_Reg_Clues_Dashboard
    {
        [Key]
        public int Prt_Id { get; set; }
        public int Prt_P_C { get; set; }
        public int Prt_Type { get; set; }
        public int Prt_Gender { get; set; }
        public string Prt_First_Name { get; set; }
        public string Prt_Last_Name { get; set; }
        public string Prt_Company_Name { get; set; }
        public string Prt_Person_NationalID { get; set; }
        public string Prt_Company_NationalID { get; set; }
        public string Prt_Nationality { get; set; }
        public string Prt_Religion { get; set; }
        public string Prt_IDNumber { get; set; }
        public string Prt_IDSerial { get; set; }
        public string Prt_FatherName { get; set; }
        public int Prt_BirthPlace_Id_Fk { get; set; }
        public DateTime? Prt_BirthDate { get; set; }
        public DateTime? Prt_IssuanceDate { get; set; }
        public int Prt_IssuancePlace_Id_Fk { get; set; }
        public string Prt_LastModifier_User_Id_Fk { get; set; }
        public DateTime Prt_LastModificationDate { get; set; }
        public string Prt_Mobile_Tel { get; set; }
        public string Prt_Main_Tel { get; set; }
        public string Prt_Office_Tel { get; set; }
        public string Prt_Factory_Tel { get; set; }
        public string Prt_Internal_Tel { get; set; }
        public string Prt_Fax_Tel { get; set; }
        public string Prt_Email { get; set; }
        public string Prt_WebSite { get; set; }
        public int Prt_Post { get; set; }
        public string Prt_Post_Title { get; set; }
        public int Prt_Last_Status { get; set; }
        public int Prt_Industry_Id_Fk { get; set; }
        public int Prt_Sub_Industry_Id_Fk { get; set; }
        public string Prt_Request_Product_Name { get; set; }
        public string Prt_Request_Product_Type { get; set; }
        public int Prt_Country_Id_Fk { get; set; }
        public int Prt_State_Id_Fk { get; set; }
        public int Prt_City_Id_Fk { get; set; }
        public int Prt_Area_Id_Fk { get; set; }
        public string Prt_PostCode { get; set; }
        public string Prt_Address { get; set; }
        public string Prt_Description { get; set; }
        public string Prt_Creator_User_Id_Fk { get; set; }
        public long Prt_By_User_Id_Fk { get; set; }
        public DateTime? Prt_Create_Date { get; set; }
        public string persons { get; set; }
        public string Campains { get; set; }
        public string tels { get; set; }
        public string Address { get; set; }
        public int? Act_Status_His { get; set; }
        public string ActHis_Result { get; set; }
        public string Act_User_Worker_History_Full_Name { get; set; }
        public string ActHis_Worker_User_Id_Fk { get; set; }
        //public string Prt_Show_Name { get; set; }  
        public string Prt_User_First_Name { get; set; }
        public string Prt_User_Last_Name { get; set; }

        public string Branch_Name { get; set; }
        public string List_Tel { get; set; }
        public string Foll_Expert_Full_Name { get; set; }
        public string Foll_Result { get; set; }
        public int? Foll_Status { get; set; }
        public int? Foll_Area_Code { get; set; }
        public int? Foll_Area_Id { get; set; }
        public int? Prt_Call_In_Out { get; set; }
        public string Prt_Request_Part { get; set; }
        public int? countofq { get; set; }
        public int? countofi { get; set; }
        public int? CountQSamaneh { get; set; }
        public string State_Name { get; set; }
        public string IndustryName { get; set; }
        public string PCA_Type_Title { get; set; }
        public string PCA_Reference_Title { get; set; }
        public string Created_Fullname { get; set; }
    }
    public class TM_Adver_Social_Telegram_ViewModel
    {
        public int RT_Id { get; set; }
        public DateTime RT_Create_Date { get; set; }
        public string RT_Create_User_Id { get; set; }
        public string RT_Name { get; set; }
        public string RT_Subject { get; set; }
        public string RT_Body { get; set; }
        public string RT_Description { get; set; }
        public int RT_Status { get; set; }
        public int RT_Type { get; set; }
        public DateTime? RT_Date1 { get; set; }
        public DateTime? RT_Date2 { get; set; }
        public string RT_Text1 { get; set; }
        public string RT_Text2 { get; set; }
        public int RT_Select1 { get; set; }
        public int RT_Select2 { get; set; }
        public string RT_User_First_Name { get; set; }
        public string RT_User_Last_Name { get; set; }
    }

    public class TM_Adver_Social_Telegram_ViewModel_pagging
    {
        public List<TM_Adver_Social_Telegram_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    public class TM_Adver_Social_Whatsup_ViewModel
    {
        public int RT_Id { get; set; }
        public DateTime RT_Create_Date { get; set; }
        public string RT_Create_User_Id { get; set; }
        public string RT_Name { get; set; }
        public string RT_Subject { get; set; }
        public string RT_Body { get; set; }
        public string RT_Description { get; set; }
        public int RT_Status { get; set; }
        public int RT_Type { get; set; }
        public DateTime? RT_Date1 { get; set; }
        public DateTime? RT_Date2 { get; set; }
        public string RT_Text1 { get; set; }
        public string RT_Text2 { get; set; }
        public int RT_Select1 { get; set; }
        public int RT_Select2 { get; set; }
        public string RT_User_First_Name { get; set; }
        public string RT_User_Last_Name { get; set; }

    }

    public class TM_Adver_Social_Whatsup_ViewModel_pagging
    {
        public List<TM_Adver_Social_Whatsup_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    public class TM_Adver_Social_Youtube_ViewModel
    {
        public int RT_Id { get; set; }
        public DateTime RT_Create_Date { get; set; }
        public string RT_Create_User_Id { get; set; }
        public string RT_Name { get; set; }
        public string RT_Subject { get; set; }
        public string RT_Body { get; set; }
        public string RT_Description { get; set; }
        public int RT_Status { get; set; }
        public int RT_Type { get; set; }
        public DateTime? RT_Date1 { get; set; }
        public DateTime? RT_Date2 { get; set; }
        public string RT_Text1 { get; set; }
        public string RT_Text2 { get; set; }
        public int RT_Select1 { get; set; }
        public int RT_Select2 { get; set; }
        public string RT_User_First_Name { get; set; }
        public string RT_User_Last_Name { get; set; }
    }

    public class TM_Adver_Social_Youtube_ViewModel_pagging
    {
        public List<TM_Adver_Social_Youtube_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    public class TM_Adver_Social_Facebook_ViewModel
    {
        public int RT_Id { get; set; }
        public DateTime RT_Create_Date { get; set; }
        public string RT_Create_User_Id { get; set; }
        public string RT_Name { get; set; }
        public string RT_Subject { get; set; }
        public string RT_Body { get; set; }
        public string RT_Description { get; set; }
        public int RT_Status { get; set; }
        public int RT_Type { get; set; }
        public DateTime? RT_Date1 { get; set; }
        public DateTime? RT_Date2 { get; set; }
        public string RT_Text1 { get; set; }
        public string RT_Text2 { get; set; }
        public int RT_Select1 { get; set; }
        public int RT_Select2 { get; set; }
        public string RT_User_First_Name { get; set; }
        public string RT_User_Last_Name { get; set; }
    }

    public class TM_Adver_Social_Facebook_ViewModel_pagging
    {
        public List<TM_Adver_Social_Facebook_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    public class TM_Adver_Social_Aparat_ViewModel
    {
        public int RT_Id { get; set; }
        public DateTime RT_Create_Date { get; set; }
        public string RT_Create_User_Id { get; set; }
        public string RT_Name { get; set; }
        public string RT_Subject { get; set; }
        public string RT_Body { get; set; }
        public string RT_Description { get; set; }
        public int RT_Status { get; set; }
        public int RT_Type { get; set; }
        public DateTime? RT_Date1 { get; set; }
        public DateTime? RT_Date2 { get; set; }
        public string RT_Text1 { get; set; }
        public string RT_Text2 { get; set; }
        public int RT_Select1 { get; set; }
        public int RT_Select2 { get; set; }
        public string RT_User_First_Name { get; set; }
        public string RT_User_Last_Name { get; set; }
    }

    public class TM_Adver_Social_Aparat_ViewModel_pagging
    {
        public List<TM_Adver_Social_Aparat_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    public class TM_Adver_Social_Pinterest_ViewModel
    {
        public int RT_Id { get; set; }
        public DateTime RT_Create_Date { get; set; }
        public string RT_Create_User_Id { get; set; }
        public string RT_Name { get; set; }
        public string RT_Subject { get; set; }
        public string RT_Body { get; set; }
        public string RT_Description { get; set; }
        public int RT_Status { get; set; }
        public int RT_Type { get; set; }
        public DateTime? RT_Date1 { get; set; }
        public DateTime? RT_Date2 { get; set; }
        public string RT_Text1 { get; set; }
        public string RT_Text2 { get; set; }
        public int RT_Select1 { get; set; }
        public int RT_Select2 { get; set; }
        public string RT_User_First_Name { get; set; }
        public string RT_User_Last_Name { get; set; }
    }

    public class TM_Adver_Social_Pinterest_ViewModel_pagging
    {
        public List<TM_Adver_Social_Pinterest_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    public class TM_Adver_Social_Twitter_ViewModel
    {
        public int RT_Id { get; set; }
        public DateTime RT_Create_Date { get; set; }
        public string RT_Create_User_Id { get; set; }
        public string RT_Name { get; set; }
        public string RT_Subject { get; set; }
        public string RT_Body { get; set; }
        public string RT_Description { get; set; }
        public int RT_Status { get; set; }
        public int RT_Type { get; set; }
        public DateTime? RT_Date1 { get; set; }
        public DateTime? RT_Date2 { get; set; }
        public string RT_Text1 { get; set; }
        public string RT_Text2 { get; set; }
        public int RT_Select1 { get; set; }
        public int RT_Select2 { get; set; }
        public string RT_User_First_Name { get; set; }
        public string RT_User_Last_Name { get; set; }
    }

    public class TM_Adver_Social_Twitter_ViewModel_pagging
    {
        public List<TM_Adver_Social_Twitter_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    public class TM_All_Meetings_ViewModel_pagging
    {
        public List<TM_All_Meetings_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Adver_Social_Instagram_ViewModel
    {
        [Key]
        public int AdSoInsta_Id { get; set; }
        public DateTime AdSoInsta_Request_Date { get; set; }
        public string AdSoInsta_User_Id_Fk { get; set; }
        public DateTime? AdSoInsta_Show_Date { get; set; }
        public string AdSoInsta_Show_Date_Text { get; set; }
        public int AdSoInsta_Content_Type { get; set; }
        public string AdSoInsta_Content_Subject { get; set; }
        public string AdSoInsta_Content_Description { get; set; }
        public string AdSoInsta_Hashtag { get; set; }
        public int AdSoInsta_Show_Type { get; set; }
        public string AdSoInsta_Description { get; set; }
        public int AdSoInsta_Status { get; set; }
        public int AdSoInsta_No { get; set; }
        public int AdSoInsta_Type { get; set; }
        public string AdSoInsta_Time { get; set; }
        public int AdSoInsta_Day { get; set; }
        public string Creator_Full_Name { get; set; }
        public string User_Full_Name { get; set; }

        //=====================================

        public int? Act_Status_His { get; set; }
        public string ActHis_Result { get; set; }
        public string Act_User_Worker_History_Full_Name { get; set; }
        public string ActHis_Worker_User_Id_Fk { get; set; }
    }

    public class TM_Adver_Social_Instagram_ViewModel_pagging
    {
        public List<TM_Adver_Social_Instagram_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Adver_Email_ViewModel
    {
        [Key]
        public int RT_Id { get; set; }
        public DateTime RT_Create_Date { get; set; }
        public string RT_Create_User_Id { get; set; }
        public string RT_Subject { get; set; }
        public string RT_Body { get; set; }
        public string RT_Saver_FullName { get; set; }
    }

    public class TM_Adver_Email_ViewModel_pagging
    {
        public List<TM_Adver_Email_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_All_HSCode_Setting_ViewModel
    {
        [Key]
        public int Set_ID { get; set; }
        public string Set_Name { get; set; }
        public string Set_Desc { get; set; }
        public DateTime Set_CreateDate { get; set; }
        public string Set_Creator_User_Id_Fk { get; set; }
        public string Set_User_FullName { get; set; }
        public bool Set_IsDeleted { get; set; }
    }
    public class TM_All_HSCode_Setting_ViewModel_pagging
    {
        public List<TM_All_HSCode_Setting_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    public class TM_All_Delivery_Method_Setting_ViewModel
    {
        [Key]
        public int Set_ID { get; set; }
        public string Set_Name { get; set; }
        public string Set_Desc { get; set; }
        public DateTime Set_CreateDate { get; set; }
        public string Set_Creator_User_Id_Fk { get; set; }
        public string Set_User_FullName { get; set; }
        public bool Set_IsDeleted { get; set; }
    }
    public class TM_All_Delivery_Method_Setting_ViewModel_pagging
    {
        public List<TM_All_Delivery_Method_Setting_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    public class TM_All_MaterialOfSteel_Setting_ViewModel
    {
        [Key]
        public int Set_ID { get; set; }
        public string Set_Name { get; set; }
        public string Set_Desc { get; set; }
        public DateTime Set_CreateDate { get; set; }
        public string Set_Creator_User_Id_Fk { get; set; }
        public string Set_User_FullName { get; set; }
        public bool Set_IsDeleted { get; set; }
    }
    public class TM_All_MaterialOfSteel_Setting_ViewModel_pagging
    {
        public List<TM_All_MaterialOfSteel_Setting_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    public class TM_All_SurfaceOfSteel_Setting_ViewModel
    {
        [Key]
        public int Set_ID { get; set; }
        public string Set_Name { get; set; }
        public string Set_Desc { get; set; }
        public DateTime Set_CreateDate { get; set; }
        public string Set_Creator_User_Id_Fk { get; set; }
        public string Set_User_FullName { get; set; }
        public bool Set_IsDeleted { get; set; }
    }
    public class TM_All_SurfaceOfSteel_Setting_ViewModel_pagging
    {
        public List<TM_All_SurfaceOfSteel_Setting_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    public class TM_All_DimensionOfSteel_Setting_ViewModel
    {
        [Key]
        public int Set_ID { get; set; }
        public string Set_Name { get; set; }
        public string Set_Desc { get; set; }
        public DateTime Set_CreateDate { get; set; }
        public string Set_Creator_User_Id_Fk { get; set; }
        public string Set_User_FullName { get; set; }
        public bool Set_IsDeleted { get; set; }
    }
    public class TM_All_DimensionOfSteel_Setting_ViewModel_pagging
    {
        public List<TM_All_DimensionOfSteel_Setting_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Improgress_Projects_Systems_Methods_Attachments_List_Query_ViewModel
    {
        public List<TM_Improgress_Projects_Systems_Methods_Attachments_Query> TM_Improgress_Projects_Systems_Methods_Attachments_Query_All { get; set; }

    }
    public class TM_AllIndustry_ViewModel2
    {
        [Key]
        public int IndustryID { get; set; }
        public string IndustryName { get; set; }
        public DateTime? Industry_CreateDate { get; set; }
        public string Industry_Creator_User_Id_Fk { get; set; }
        public string Industry_User_FullName { get; set; }
        public int? ParentIndustryID { get; set; }
        public string ParentIndustry_Name { get; set; }
        public int? ClueCount { get; set; }
        public int? CustomerCount { get; set; }
        public bool Industry_IsDeleted { get; set; }
    }
    public class TM_AllIndustry_ViewModel2_pagging
    {
        public List<TM_AllIndustry_ViewModel2> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Request_Route_ViewModel_pagging
    {
        public List<TM_Request_Route_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Database_Operation_Request_ViewModel

    {
        [Key]
        public int DOR_Id { get; set; }
        public string DOR_Title { get; set; }
        public string DOR_Request_Text { get; set; }
        public int DOR_Database_Type { get; set; }
        public int DOR_Status { get; set; }
        public string DOR_Description { get; set; }
        public DateTime? DOR_CreateDate { get; set; }
        public string DOR_Create_User_Id_FK { get; set; }
        public string User_FullName { get; set; }
        public bool DOR_IsDeleted { get; set; }
        public string DOR_Business_Need { get; set; }
        public string DOR_Grain { get; set; }
        public string DOR_Data_Conditions { get; set; }
        public DateTime? DOR_Data_From_Date { get; set; }
        public string DOR_Data_From_Date_Text { get; set; }
        public int? DOR_Data_Display { get; set; }
    }
    public class TM_Database_Operation_Request_Attachments__List_Query_ViewModel
    {
        public List<TM_Database_Operation_Request_Attachments_Query> TM_Database_Operation_Request_Attachments_Query_All { get; set; }

    }
    //ویو مدل برای API
    public class PriceApiRequest_ViewModel
    {
        public int id { get; set; }

        public int productId { get; set; }

        public long amount { get; set; }
    }

    //مدل برای پاسخ درخواست
    public class PriceApiResponse
    {
        public bool success { get; set; }

        public string message { get; set; }

        public PriceApiResponseData data { get; set; }
    }

    public class PriceApiResponseData
    {
        public List<int> successfulPriceIds { get; set; }

        public Dictionary<string, string> failedItems { get; set; }
    }
    //نمایش روابط فرم های بهبود مستمر
    public class DocumentRelationshipViewModel
    {
        public string CurrentDocumentType { get; set; }

        public int CurrentDocumentId { get; set; }

        public string CurrentDocumentTitle { get; set; }

        public int? ProblemId { get; set; }

        public List<RelationRowViewModel> Incidents { get; set; }

        public List<RelationRowViewModel> Analyses { get; set; }

        public List<RelationRowViewModel> CorrectiveActions { get; set; }
    }

    public class RelationRowViewModel
    {
        public int Id { get; set; }

        public int? ProblemId { get; set; }

        public string Title { get; set; }

        public string CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public int Status { get; set; }
    }
    public class PartyExistsViewModel
    {
        [Key]
        public int IsExists { get; set; }
    }
    //wf.Work_Flow_Process_Definition
    //تعریف فرِآیند
    public class Work_Flow_Process_Definition_ViewModel
    {
        public long WPD_Process_Definition_Id { get; set; }
        public string WPD_Code { get; set; }
        public string WPD_Title { get; set; }
        public int? WPD_Version { get; set; }
        public string WPD_Description { get; set; }
        public string WPD_Creator_User_Id_Fk { get; set; }
        public string WPD_Creator_Full_Name { get; set; }
        public DateTime WPD_Create_Date { get; set; }
        public bool WPD_IsDeleted { get; set; }
    }
    public class Work_Flow_Process_Definition_ViewModel_pagging
    {
        public List<Work_Flow_Process_Definition_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    //wf.Work_Flow_Step
    //مراحل فرآیند
    public class Work_Flow_Step_ViewModel
    {
        public long WFS_Step_Id { get; set; }
        public long WFS_Process_Definition_Id_Fk { get; set; }
        public string WFS_Title { get; set; }
        public bool WFS_Is_Start_Step { get; set; }
        public int? WFS_Approval_Type { get; set; }
        public string WFS_Description { get; set; }
        public string WFS_Creator_User_Id_Fk { get; set; }
        public string WFS_Creator_Full_Name { get; set; }
        public DateTime WFS_Create_Date { get; set; }
        public bool WFS_IsDeleted { get; set; }
        public int? WFS_Order { get; set; }
    }
    public class Work_Flow_Step_ViewModel_pagging
    {
        public List<Work_Flow_Step_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    //wf.Work_Flow_Step_Owner
    //مالکان مرحله
    public class Work_Flow_Step_Owner_ViewModel
    {
        public long WSO_Step_Owner_Id { get; set; }
        public long? WSO_Step_Id_Fk { get; set; }
        public string WSO_Step_Title { get; set; }
        public long? WSO_Process_Id_Fk { get; set; }
        public string WSO_Process_Title { get; set; }
        public string WSO_User_Id_Fk { get; set; }
        public string WSO_User_FullName { get; set; }
        public int? WSO_Chart_Id_Fk { get; set; }
        public int? WSO_Position_Id_Fk { get; set; }
        public string WSO_Position_Name { get; set; }
        public string WSO_Creator_User_Id_Fk { get; set; }
        public string WSO_Creator_User_FullName { get; set; }
        public DateTime WSO_Create_Date { get; set; }
        public bool WSO_IsDeleted { get; set; }
        public int? WSO_Owner_Type { get; set; }
        public int? WSO_Resolver_Id_Fk { get; set; }
    }
    public class Work_Flow_Step_Owner_ViewModel_pagging
    {
        public List<Work_Flow_Step_Owner_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    //wf.Work_Flow_Transition
    //انتقال فرآیند
    public class Work_Flow_Transition_ViewModel
    {
        public long WFT_Transition_Id { get; set; }
        public long? WFT_Process_Definition_Id_Fk { get; set; }
        public string WFT_Process_Definition_Title { get; set; }
        public long? WFT_From_Step_Id_Fk { get; set; }
        public string WFT_From_Step_Title { get; set; }
        public long? WFT_To_Step_Id_Fk { get; set; }
        public string WFT_To_Step_Title { get; set; }
        public int? WFT_Trigger_Type { get; set; }
        public long? WFT_Action_Id_Fk { get; set; }
        public string WFT_Action_Title { get; set; }
        public string WFT_Event_Code { get; set; }
        public int? WFT_Priority { get; set; }
        public string WFT_Description { get; set; }
        public string WFT_Creator_User_Id_Fk { get; set; }
        public string WFT_Creator_User_FullName { get; set; }
        public DateTime WFT_Create_Date { get; set; }
        public bool WFT_IsDeleted { get; set; }
    }
    public class Work_Flow_Transition_ViewModel_pagging
    {
        public List<Work_Flow_Transition_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }


    //wf.Work_Flow_Transition
    //شرط های انتقال فرآیند
    public class Work_Flow_Transition_Condition_ViewModel
    {
        public long WFTC_Condition_Id { get; set; }
        public long? WFTC_Transition_Id_Fk { get; set; }
        public int? WFTC_Condition_Type { get; set; }
        public string WFTC_Expression { get; set; }
        public string WFTC_Rule_Code { get; set; }
        public string WFTC_Expected_Value { get; set; }
        public int? WFTC_Display_Order { get; set; }
        public string WFTC_Creator_User_Id_Fk { get; set; }
        public string WFTC_Creator_User_FullName { get; set; }
        public DateTime WFTC_Create_Date { get; set; }
        public bool WFTC_IsDeleted { get; set; }
    }
    public class Work_Flow_Transition_Condition_ViewModel_pagging
    {
        public List<Work_Flow_Transition_Condition_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    #region فرآیندها

    //ویو مدل اقدامات
    public class Work_Flow_Action_ViewModel
    {
        [Key]
        public long WFA_Action_Id { get; set; }
        public string WFA_Code { get; set; }
        public string WFA_Title { get; set; }
        public bool WFA_Is_Active { get; set; }
        public string WFA_Description { get; set; }
        public string WFA_Creator_User_Id_FK { get; set; }
        public DateTime? WFA_Created_Date { get; set; }
        public bool WFA_IsDeleted { get; set; }
        public string WFA_Creator_Full_Name { get; set; }
    }

    //پیجینگ اقدامات
    public class Work_Flow_Action_ViewModel_pagging
    {
        public List<Work_Flow_Action_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    //ووی مدل اقدامات مجاز برای هر فرایند
    public class Work_Flow_Process_Action_ViewModel
    {
        [Key]
        public long WPA_Process_Action_Id { get; set; }
        public long WPA_Process_Definition_Id_Fk { get; set; }
        public long WPA_Action_Id_Fk { get; set; }
        public string WPA_Creator_User_Id_FK { get; set; }
        public DateTime? WPA_Created_Date { get; set; }
        public bool WPA_IsDeleted { get; set; }
        public string WPA_Creator_Full_Name { get; set; }
        public string WPA_Action_Title_For_Process { get; set; }
    }

    //پیجینگ اقدام برای هر فرایند
    public class Work_Flow_Process_Action_ViewModel_pagging
    {
        public List<Work_Flow_Process_Action_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    //ویو مدل برای اقدامات مجاز برای هر مرحله ی فرایند
    public class Work_Flow_Step_Action_ViewModel
    {
        [Key]
        public long WSA_Step_Action_Id { get; set; }
        public long WSA_Step_Id_Fk { get; set; }
        public long WSA_Action_Id_Fk { get; set; }
        public int WSA_Display_Order { get; set; }
        public bool WSA_Is_Active { get; set; }
        public string WSA_Creator_User_Id_FK { get; set; }
        public DateTime? WSA_Created_Date { get; set; }
        public bool WSA_IsDeleted { get; set; }
        public string WSA_Creator_Full_Name { get; set; }
        public string WSA_Action_Title_For_Step { get; set; }
    }


    //پیجینگ اقدام برای هرمرحله فرایند
    public class Work_Flow_Step_Action_ViewModel_pagging
    {
        public List<Work_Flow_Step_Action_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    //ویو مدل نمونه اجرای فرایند
    public class Work_Flow_Process_Instance_ViewModel
    {
        [Key]
        public long WPI_Process_Instance_Id { get; set; }
        public long WPI_Process_Definition_Id_Fk { get; set; }
        public long? WPI_Current_Step_Id_Fk { get; set; }
        public string WPI_Table_Name { get; set; }
        public long WPI_Record_Id_Fk { get; set; }
        public int WPI_Status { get; set; }
        public long? WPI_Result_Action_Id_Fk { get; set; }
        public string WPI_Started_By_User_Id_Fk { get; set; }
        public DateTime? WPI_Started_Date { get; set; }
        public DateTime? WPI_Completed_Date { get; set; }
        public string WPI_Description { get; set; }
        public string WPI_Started_By_User_FullName { get; set; }
        public string WPI_Process_Definition_Title { get; set; }
        public string WPI_Current_Step_Title { get; set; }
        public string WPI_Result_Action_Title { get; set; }
        public string WPI_Completed_Date_Text { get; set; }
    }


    //ویو مدل کوئری نمونه اجرای فرایند
    public class Work_Flow_Process_Instance_ViewModel_Query
    {
        [Key]
        public long WPI_Process_Instance_Id { get; set; }
        public long WPI_Process_Definition_Id_Fk { get; set; }
        public long? WPI_Current_Step_Id_Fk { get; set; }
        public string WPI_Table_Name { get; set; }
        public long WPI_Record_Id_Fk { get; set; }
        public int WPI_Status { get; set; }
        public long? WPI_Result_Action_Id_Fk { get; set; }
        public string WPI_Started_By_User_Id_Fk { get; set; }
        public DateTime? WPI_Started_Date { get; set; }
        public DateTime? WPI_Completed_Date { get; set; }
        public string WPI_Description { get; set; }
        public string WPI_Started_By_User_FullName { get; set; }
        public string WPI_Process_Definition_Title { get; set; }
        public string WPI_Current_Step_Title { get; set; }
        public string WPI_Result_Action_Title { get; set; }
    }


    //پیجینگ نمونه فرایند
    public class Work_Flow_Process_Instance_ViewModel_pagging
    {
        public List<Work_Flow_Process_Instance_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    //تاریخچه
    public class Work_Flow_Instance_History_ViewModel
    {
        [Key]
        public long WIH_History_Id { get; set; }
        public long WIH_Process_Instance_Id_Fk { get; set; }
        public long? WIH_Assignment_Id_Fk { get; set; }
        public long? WIH_From_Step_Id_Fk { get; set; }
        public long? WIH_To_Step_Id_Fk { get; set; }
        public long? WIH_Action_Id_Fk { get; set; }
        public int WIH_Trigger_Type { get; set; }
        public string WIH_Event_Code { get; set; }
        public string WIH_Actor_User_Id_Fk { get; set; }
        public string WIH_Comment { get; set; }
        public DateTime? WIH_Action_Date { get; set; }
        public string WIH_Actor_FullName { get; set; }
        public string WIH_From_Step_Title { get; set; }
        public string WIH_To_Step_Title { get; set; }
        public string WIH_Action_Title { get; set; }
        public string WIH_Table_Name { get; set; }
        public long? WIH_record_Id { get; set; }
        public string WIH_Process_Definition_Title { get; set; }

    }


    //پیجینگ تاریخچه
    public class Work_Flow_Instance_History_ViewModel_pagging
    {
        public List<Work_Flow_Instance_History_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }


    //ویو مدل کوئری کارهای محول شده کاربران
    public class Work_Flow_Assignment_ViewModel_Query
    {
        [Key]
        public long WAS_Assignment_Id { get; set; }
        public long WAS_Process_Instance_Id_Fk { get; set; }
        public long WAS_Step_Id_Fk { get; set; }
        public string WAS_User_Id_Fk { get; set; }
        public long? WAS_Position_Id_Fk { get; set; }
        public long? WAS_Parent_Assignment_Id_Fk { get; set; }
        public long WAS_Status_Id_Fk { get; set; }
        public long? WAS_Action_Id_Fk { get; set; }
        public string WAS_Comment { get; set; }
        public DateTime? WAS_Completed_Date { get; set; }
        public DateTime? WAS_Craeted_Date { get; set; }
        public string Owner_User_FullName { get; set; }
        public string Process_Title { get; set; }
        public string Step_Title { get; set; }
        public string Action_Title { get; set; }
        public string Owner_Position { get; set; }
        public string Status_Title { get; set; }
        //public string Previous_Owner { get; set; }
    }

    //ویو مدل کارهای محول شده کاربران
    public class Work_Flow_Assignment_ViewModel
    {
        [Key]
        public long WAS_Assignment_Id { get; set; }
        public long WAS_Process_Instance_Id_Fk { get; set; }
        public long WAS_Step_Id_Fk { get; set; }
        public string WAS_User_Id_Fk { get; set; }
        public long? WAS_Position_Id_Fk { get; set; }
        public long? WAS_Parent_Assignment_Id_Fk { get; set; }
        public long WAS_Status_Id_Fk { get; set; }
        public long? WAS_Action_Id_Fk { get; set; }
        public string WAS_Comment { get; set; }
        public DateTime? WAS_Completed_Date { get; set; }
        public DateTime? WAS_Craeted_Date { get; set; }
        public string Owner_User_FullName { get; set; }
        public string Process_Title { get; set; }
        public string Step_Title { get; set; }
        public string Action_Title { get; set; }
        public string Owner_Position { get; set; }
        //public string Previous_Owner { get; set; }
        public string Completed_Date_Text { get; set; }
        public string Status_Title { get; set; }
    }



    //پیجینگ وظایف محول شده کاربران
    public class Work_Flow_Assignment_ViewModel_pagging
    {
        public List<Work_Flow_Assignment_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }


    //ویو مدل وضعیت   کارهای محول شده به کاربران
    public class Work_Flow_Assignment_Status_ViewModel
    {
        [Key]
        public long WFAS_Id { get; set; }
        public string WFAS_Title { get; set; }
        public string WFAS_Code { get; set; }
        public DateTime? WFAS_Created_Date { get; set; }
        public string WFAS_Creator_User_Id_FK { get; set; }
        public bool WFAS_IsDeleted { get; set; }
        public string WFAS_Creator_FullName { get; set; }
    }


    //پیجینگ وضعیت وظایف محول شده کاربران
    public class Work_Flow_Assignment_Status_ViewModel_pagging
    {
        public List<Work_Flow_Assignment_Status_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }


    //ویو مدل برای پاپ آپ بررسی کار محول شده به کاربران
    public class Work_Flow_Assignment_Review_ViewModel
    {
        // اطلاعات وظیفه محول‌شده
        public Work_Flow_Assignment_ViewModel Assignment { get; set; }

        // اطلاعات نمونه اجرای فرآیند
        public Work_Flow_Process_Instance_ViewModel ProcessInstance { get; set; }

        // اطلاعات رکورد اصلی
        public string Request_Title { get; set; }
        public string Request_Description { get; set; }

        // ثبت‌کننده رکورد اصلی
        public string Request_Creator_FullName { get; set; }
        public DateTime? Request_Created_Date { get; set; }

        // اقدامات مجاز همین مرحله
        public List<Work_Flow_Step_Action_ViewModel> AllowedActions
        { get; set; } = new List<Work_Flow_Step_Action_ViewModel>();

        // توضیحات کاربر بررسی‌کننده
        public string Review_Comment { get; set; }
    }

    //ثبت اقدام بعد از بررسی
    public class WorkflowDecisionViewModel
    {
        public long AssignmentId { get; set; }

        public long SelectedStepActionId { get; set; }

        public string Comment { get; set; }
    }

    #endregion
    public class TM_Request_For_Gifts_Attachments_Query_ViewModel
    {
        public List<TM_Request_For_Gifts_Attachments_Query> TM_Request_For_Gifts_Attachments_Query_All { get; set; }
    }
    public class TM_All_Calls_ViewModel3_pagging
    {
        public List<TM_All_Calls_ViewModel3> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class CustomerOverdueInvoice
    {
        [Key]
        public string CustomerCode { get; set; }

        public string CustomerName { get; set; }

        public string SecondCode { get; set; }

        public string SalesExpertName { get; set; }

        public decimal? TotalUnsettled { get; set; }

        public decimal? TotalOverdue { get; set; }

        public decimal? MaxOverdueAmount { get; set; }

        public DateTime? SettlementFromPermitDate { get; set; }

        public int? PaymentDelayDays { get; set; }
    }
    public class CustomerOverdueInvoice_pagging
    {
        public List<CustomerOverdueInvoice> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class TM_Benchmark_Evaluation_Amount_ViewModel
    {
        [Key]
        public int BEA_Id { get; set; }
        public int BEA_InDex { get; set; }
        public int BEA_Post_Level { get; set; }
        public string BEA_Post { get; set; }
        public decimal? BEA_Price { get; set; }
        public decimal? BEA_From_Amount { get; set; }
        public decimal? BEA_UpTo_Amount { get; set; }
        public bool BEA_IsDeleted { get; set; }
        public DateTime BEA_Create_Date { get; set; }
        public string BEA_Create_User_Id { get; set; }
        public string BEA_Create_User_FullName { get; set; }
        public DateTime BEA_LastModificationDate { get; set; }
    }
    public class BrokerId
    {
        [Key]
        public long BrokerID { get; set; }
    }
    public class SalesReportCard
    {
        [Key]
        public int RowNo { get; set; }
        public string ReportTitle { get; set; }
        public decimal? TotalNetPrice { get; set; }
        public decimal? TotalReturnNetPrice { get; set; }
        public decimal? NetSales { get; set; }
        public decimal? Index { get; set; }
        public decimal? BenchmarkPrice { get; set; }
        public decimal? TotalBenchmarkAmount { get; set; }
    }
    public class Books_ViewModel_pagging
    {
        public List<BooksIndexViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    //تماسها و صحبت ها با روانشناس
    public class TM_All_Comunicate_With_Therapist_ViewModel
    {
        [Key]
        public int ACWT_Id { get; set; }
        public string ACWT_Contact_User_Id_Fk { get; set; }
        public int ACWT_Communicate_Type { get; set; }
        public string ACWT_Part_Name { get; set; }
        public string ACWT_Title { get; set; }
        public string ACWT_Desc { get; set; }
        public string ACWT_Action_Taken { get; set; }
        public string ACWT_HR_Answer { get; set; }
        public bool ACWT_Security { get; set; }
        public string ACWT_Managment_Note { get; set; }
        public int ACWT_Status { get; set; }
        public string ACWT_Creator_User_Id_Fk { get; set; }
        public DateTime? ACWT_Created_Date { get; set; }
        public bool ACWT_IsDeleted { get; set; }
        public string ACWT_Creator_FullName { get; set; }
        public string ACWT_Contact_FullName { get; set; }
    }

    public class TM_All_Comunicate_With_Therapist_ViewModel_pagging
    {
        public List<TM_All_Comunicate_With_Therapist_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    public class TM_All_Comunicate_With_Therapist_Attachments_List_Query_ViewModel

    {
        public List<TM_All_Comunicate_With_Therapist_Attachments_Query> TM_All_Comunicate_With_Therapist_Attachments_List_Query_All { get; set; }

    }
    public class TM_Problem_Analysis_Attachments_Query_ViewModel
    {
        public List<TM_Problem_Analysis_Attachments_Query> TM_Problem_Analysis_Attachments_Query_All { get; set; }
    }

    public class TM_Corrective_Action_Attachment_Query_ViewModel
    {
        public List<TM_Corrective_Action_Attachment_Query> TM_Corrective_Action_Attachments_Query_All { get; set; }
    }

    public class TM_ProReason_ViewModel2_pagging
    {
        public List<TM_ProReason_ViewModel2> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    #region API درخواست استعلام از سایت
    public class OrderInquiryRequest_Model
    {
        // Customer information   اطلاعات سرنخ
        public string Mobile { get; set; }  //شماره موبایل

        public int? CustomerType { get; set; }  // (نوع (حقیقی/حقوقی 

        public string FirstName { get; set; } //نام 

        public string LastName { get; set; }  //نام خانوادگی

        public string CompanyName { get; set; }  //نام شرکت

        // Order information  اطلاعات سفارش
        public long? OrderId { get; set; }  //آیدی سفارش

        public string OrderNumber { get; set; }  //شماره سفارش

        public DateTime? OrderDate { get; set; }  //تاریخ سفارش

        // Order items  //لیست اقلام سفارش
        public List<OrderInquiryItem_Model> Items { get; set; }
    }

    public class OrderInquiryItem_Model
    {
        public long? ItemId { get; set; }  //آیدی قلم سفارش

        public int? ProductCode { get; set; }  //کد کالا

        public int? Unit { get; set; }  //واحد سنجش

        public decimal? Quantity { get; set; }  //(مقدار (براساس واحد سنجش 

        public decimal? QuantityKg { get; set; }  // (مقدار (بر اساس کیلوگرم   

        public decimal? UnitAmount { get; set; }  // (فی مبلغ (همان اعلام قیمت روزانه که به آنها اعلام شده

        //public decimal TotalAmount { get; set; } //مبلغ کل  مبلغ کل محاسبه میشود ===> مقدار بر ساس واحد سنجش * فی مبلغ
    }


    public class OrderInquiry_Result_DTO
    {
        public long CustomerOrClueID { get; set; }  //شناسه سرنخ یا مشتری 
        public long? SalesExpertRahId { get; set; }  // شناسه کارشناس  فروش  راهکاران
        public string SalesExpertUserId { get; set; } //کارشناس پیگیری کننده در سامانه
        public string SalesExpertName { get; set; } //نام کارشناس فروش
        public int CustomerSource { get; set; }  //راهکاران یا سامانه
    }
    #endregion

    #region  استعلام سایت از سایت
    public class TM_Order_Inquiry_ViewModel_Query
    {
        [Key]
        public int OI_Id { get; set; }
        public long OI_Order_Id { get; set; }
        public string OI_Order_Number { get; set; }
        public DateTime OI_Order_Date { get; set; }
        public long OI_Order_Item_Id { get; set; }
        public int OI_Product_Code { get; set; }
        public string OI_Product_Code_Rah { get; set; }
        public int OI_Unit { get; set; }
        public decimal? OI_Quantity_Unit { get; set; }
        public decimal? OI_Quantity_Kg { get; set; }
        public decimal OI_Daily_Amount { get; set; }
        public decimal OI_Total_Amount { get; set; }
        public long OI_Customer_Or_Clue_Id_Fk { get; set; }
        public int OI_Type { get; set; }
        public string OI_Clue_Or_Customer_Phone { get; set; }
        public int OI_Status { get; set; }
        public decimal? OI_Unit_Price { get; set; }
        public decimal? OI_Weight { get; set; }
        public long? OI_Sales_Expert_Rah_Id { get; set; }
        public string OI_Sales_Expert_User_Id { get; set; }
        public DateTime OI_Create_Date { get; set; }
        public string OI_Creator_User_Id_Fk { get; set; }
        public bool OI_IsDeleted { get; set; }
        public string OI_Creator_FullName { get; set; }
        public string OI_Sales_Expert_User_FullName { get; set; }
        public string OI_Sales_Expert_Rah_FullName { get; set; }
        public string UnitName { get; set; }
        public string Clue_FullName { get; set; }
        public string Customer_FullName { get; set; }
    }

    public class TM_Order_Inquiry_ViewModel
    {
        [Key]
        public int OI_Id { get; set; }
        public long OI_Order_Id { get; set; }
        public string OI_Order_Number { get; set; }
        public DateTime OI_Order_Date { get; set; }
        public long OI_Order_Item_Id { get; set; }
        public int OI_Product_Code { get; set; }
        public string OI_Product_Code_Rah { get; set; }
        public int OI_Unit { get; set; }
        public decimal? OI_Quantity_Unit { get; set; }
        public decimal? OI_Quantity_Kg { get; set; }
        public decimal OI_Daily_Amount { get; set; }
        public decimal OI_Total_Amount { get; set; }
        public long OI_Customer_Or_Clue_Id_Fk { get; set; }
        public int OI_Type { get; set; }
        public string OI_Clue_Or_Customer_Phone { get; set; }
        public int OI_Status { get; set; }
        public decimal? OI_Unit_Price { get; set; }
        public decimal? OI_Weight { get; set; }
        public long? OI_Sales_Expert_Rah_Id { get; set; }
        public string OI_Sales_Expert_User_Id { get; set; }
        public DateTime OI_Create_Date { get; set; }
        public string OI_Creator_User_Id_Fk { get; set; }
        public bool OI_IsDeleted { get; set; }
        public string OI_Creator_FullName { get; set; }
        public string OI_Sales_Expert_User_FullName { get; set; }
        public string OI_Sales_Expert_Rah_FullName { get; set; }
        public string OI_Order_Date_Text { get; set; }
        public string UnitName { get; set; }
        public string Clue_FullName { get; set; }
        public string Customer_FullName { get; set; }
    }




    public class TM_Order_Inquiry_ViewModel_pagging
    {
        public List<TM_Order_Inquiry_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class ListParty_Order_Site
    {
        [Key]
        public int Prt_Id { get; set; }
        public string Prt_Show_Name { get; set; }
        public string Prt_Show_NationalID { get; set; }
    }
    #endregion
    public class ProtestRelationshipViewModel
    {
        public string CurrentDocumentType { get; set; }
        public int CurrentDocumentId { get; set; }
        public string CurrentDocumentTitle { get; set; }
        public int? ProblemId { get; set; }
        public List<RelationRowViewModel> Issues { get; set; } = new List<RelationRowViewModel>();
        public List<RelationRowViewModel> Protests { get; set; } = new List<RelationRowViewModel>();
    }

    public class TM_Banks_ViewModel
    {
        public int B_Id { get; set; }
        public string B_Name { get; set; }
        public string B_Create_User_Id_FK { get; set; }
        public string B_Create_User_FullName { get; set; }
        public DateTime B_Create_Date { get; set; }
        public bool B_IsDeleted { get; set; }
    }

    public class TM_Banks_ViewModel_pagging
    {
        public List<TM_Banks_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    #region  موتور اعلام قیمت

    //ویو مدل پروفایل هر مرجع یا تامین کننده اعلام قیمت
    public class Price_Source_Profile_ViewModel
    {
        [Key]
        public long PRP_Source_Id { get; set; }  //شناسه
        public long PRP_Source_Type_Id_Fk { get; set; }  //کلید خارجی از جدول نوع منبع
        public string PRP_Source_Display_Name { get; set; }  // نام تامیین کننده از راهکاران
        public long PRP_Supplier_Entity_Id_Fk { get; set; }  //کلید خارجی از جدول تامینن کننده ها در راهکاران
        public string PRP_Source_Website_Url { get; set; }  //نشانی وب سایت مرجع
        public bool PRP_Source_Active { get; set; }  //فعال یا غیر فعال بودن 
        public string PRP_Source_Description { get; set; }  //توضیحات
        public string PRP_Creator_User_Id_Fk { get; set; }  //شناسه کاربر ثبت کننده
        public DateTime? PRP_Created_Date { get; set; }  //تاریخ ثبت
        public bool PRP_Source_IsDeleted { get; set; }  //حذف منطقی
        public string PRP_Creator_FullName { get; set; }  //نام کاربر ثبت کننده
        public string Source_Type_Name { get; set; }  //عنوان نوع منبع
    }



    public class Price_Source_Profile_ViewModel_pagging
    {
        public List<Price_Source_Profile_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }

    //برای نشان دادن نام تامین کننده از راهکاران
    public class Party_Supplier
    {
        [Key]
        public long PartyID { get; set; }
        public long SupplierID { get; set; }
        public string FullName { get; set; }

    }


    //ویو مدل قیمت پایه های  اعلام شده از سوی منابع
    public class Price_Base_Price_ViewModel
    {
        [Key]
        public long PBP_Base_Price_Id { get; set; }  //شناسه
        public long PBP_Product_Profile_Id_Fk { get; set; }  //کلید خارجی از جدول نمونه گروه کالا
        public long PBP_Source_Profile_Id_Fk { get; set; }  // کلید خارجی از جدول منبع اعلام قیمت
        public decimal PBP_Base_Amount_Value { get; set; }  //قیمت پایه
        public long PBP_Price_Unit_Rah_Id_Fk { get; set; }  //واحد سنجش از راهکاران
        public long PBP_Currency_Unit_Rah_Id_Fk { get; set; }  //واحد ارز از راهکاران
        public DateTime? PBP_Effective_Date { get; set; }  //زمان شروع اثر گذاری قیمت
        public DateTime? PBP_Observed_Date { get; set; }  //زمان مشاهده قیمت از منبع
        public string PBP_ReferenceDocument_No { get; set; }  //شماره سند و ...
        public string PBP_Description { get; set; }  //توضیحات
        public string PBP_Creator_User_Id_Fk { get; set; }  //کاربر ثبت کننده
        public DateTime? PBP_Created_Date { get; set; }  //تاریخ ثبت
        public bool PBP_IsDeleted { get; set; }  //حذف منطقی 
        public string Source_Profile_Name { get; set; }  //نام منبع
        public string Product_Profile_Name { get; set; }  //نام نماینده کالا
        public string PBP_Creator_FullName { get; set; }
        public string Price_Unit_Rah_Name { get; set; }
        public string Currency_Unit_Rah_Name { get; set; }
    }


    public class Price_Base_Price_ViewModel_pagging
    {
        public List<Price_Base_Price_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }



    public class Currency
    {
        [Key]
        public long CurrencyID { get; set; }
        public string Title { get; set; }
    }


    //روش های تسویه
    public class Price_Payment_Method_ViewModel
    {
        [Key]
        public long PPM_Settlement_Id { get; set; }
        public int PPM_Method_Unique_Code { get; set; }
        public string PPM_Method_Display_Name { get; set; }
        public int PPM_Term_Days { get; set; }
        public string PPM_Method_Description { get; set; }
        public int PPM_Method_Sort_Order { get; set; }
        public bool PPM_Method_Active { get; set; }
        public string PPM_Creator_User_Id_Fk { get; set; }
        public DateTime? PPM_Created_Date { get; set; }
        public bool PPM_Metod_IsDeleted { get; set; }
        public string PPM_Creator_FullName { get; set; }
    }


    public class Price_Payment_Method_ViewModel_pagging
    {
        public List<Price_Payment_Method_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }


    //ویو مدل نسخه های قیمت گذاری
    public class Price_Formula_Payment_Method_Version_ViewModel
    {
        [Key]
        public long PFPMV_Version_Id { get; set; }
        public long PFPMV_Product_Profile_Id_Fk { get; set; }
        public long PFPMV_Settlement_Method_Id_Fk { get; set; }
        public int PFPMV_Sales_Channel_Code { get; set; }
        public string PFPMV_Expression_Text { get; set; }
        public DateTime? PFPMV_Effective_From_Date { get; set; }
        public DateTime? PFPMV_Effective_To_Date { get; set; }
        public bool PFPMV_Enabled_Flag { get; set; }
        public string PFPMV_Note_text { get; set; }
        public string PFPMV_Creator_User_Id_Fk { get; set; }
        public DateTime? PFPMV_Created_Date { get; set; }
        public bool PFPMV_IsDeleted { get; set; }
        public string PFPMV_Creator_FullName { get; set; }
        public string Product_Profile_Name { get; set; }
        public string Settlement_Method_Name { get; set; }
        public string Effective_From_Date_Text { get; set; }
        public string Effective_To_Date_Text { get; set; }
    }


    public class Price_Formula_Payment_Method_Version_ViewModel_Query
    {
        [Key]
        public long PFPMV_Version_Id { get; set; }
        public long PFPMV_Product_Profile_Id_Fk { get; set; }
        public long PFPMV_Settlement_Method_Id_Fk { get; set; }
        public int PFPMV_Sales_Channel_Code { get; set; }
        public string PFPMV_Expression_Text { get; set; }
        public DateTime? PFPMV_Effective_From_Date { get; set; }
        public DateTime? PFPMV_Effective_To_Date { get; set; }
        public bool PFPMV_Enabled_Flag { get; set; }
        public string PFPMV_Note_text { get; set; }
        public string PFPMV_Creator_User_Id_Fk { get; set; }
        public DateTime? PFPMV_Created_Date { get; set; }
        public bool PFPMV_IsDeleted { get; set; }
        public string PFPMV_Creator_FullName { get; set; }
        public string Product_Profile_Name { get; set; }
        public string Settlement_Method_Name { get; set; }
    }


    public class Price_Formula_Payment_Method_Version_ViewModel_pagging
    {
        public List<Price_Formula_Payment_Method_Version_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    //انواع منابع اعلام قیمت
    public class Price_Source_Type_ViewModel
    {
        public long PST_Source_Type_Id { get; set; }
        public int? PST_Source_Type_Code { get; set; }
        public string PST_Source_Type_Name { get; set; }
        public bool PST_Source_Type_Active { get; set; }
        public string PST_Creator_User_Id_Fk { get; set; }
        public string PST_Creator_User_FullName { get; set; }
        public DateTime PST_Create_Date { get; set; }
        public bool PST_IsDeleted { get; set; }
    }
    public class Price_Source_Type_ViewModel_pagging
    {
        public List<Price_Source_Type_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    //پروفایل کالا
    public class Product_Price_Profile_ViewModel
    {
        public long PPP_Profile_Id { get; set; }
        public string PPP_Profile_Display_Name { get; set; }
        public int? PPP_Pricing_Method_Code { get; set; }
        public long PPP_Price_Unit_Rah_Id_Fk { get; set; }
        public string PPP_Price_Unit_Rah_Name { get; set; }
        public long PPP_Currency_Unit_Rah_Id_Fk { get; set; }
        public string PPP_Currency_Unit_Rah_Name { get; set; }
        public bool PPP_Profile_Active { get; set; }
        public string PPP_Profile_Description_Text { get; set; }
        public string PPP_Creator_User_Id_Fk { get; set; }
        public string PPP_Creator_User_FullName { get; set; }
        public DateTime PPP_Create_Date { get; set; }
        public bool PPP_IsDeleted { get; set; }
        public decimal? Base_Amount_Value { get; set; }
        public DateTime? PBP_Created_Date { get; set; }
    }
    public class Product_Price_Profile_ViewModel_pagging
    {
        public List<Product_Price_Profile_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    public class Price_Member_Product_Names_ViewModel
    {
        public long PMP_Member_Id { get; set; }
        public long PMP_Product_Profile_Id_Fk { get; set; }
        public string PMP_Product_Profile_Name { get; set; }
        public long PMP_Product_Entity_Rah_Id_Fk { get; set; }
        public string PMP_Product_Entity_Rah_Name { get; set; }
        public int? PMP_Event_Type_Code { get; set; }
        public DateTime? PMP_Effective_Date { get; set; }
        public string PMP_Event_Notes_Text { get; set; }
        public string PMP_Creator_User_Id_Fk { get; set; }
        public string PMP_Creator_User_FullName { get; set; }
        public DateTime PMP_Create_Date { get; set; }
        public bool PMP_IsDeleted { get; set; }

    }
    public class Price_Member_Product_Names_ViewModel_pagging
    {
        public List<Price_Member_Product_Names_ViewModel> pagginglists { get; set; }
        public int CurrentPage { get; set; }
    }
    //مدل جدول داینامیک اعضای پروفایل محصول
    public class MemberProductItem
    {
        public long PMP_Product_Profile_Id_Fk { get; set; }

        public long PMP_Product_Entity_Rah_Id_Fk { get; set; }
    }
    #endregion
}

