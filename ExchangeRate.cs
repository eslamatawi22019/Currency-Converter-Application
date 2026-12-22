
using System;
using System.Collections.Generic;

namespace CurrencyConverter
{
    //انشاء كلاس وظيفته تمثيل بيانات اسعار الصرف 
    public class ExchangeRate
    {
        //داخل الكلاس خاصية التاريخ لتخزين تاريخ الاسعار وستخدمنا سرنق عشان التاريخ مخزن ب جيسون على شكل نص 
        public string Date { get; set; }
        // USD وهان للعملة الاساسية وهي 
        public string Base { get; set; }
        //وهان لتخزين قاموس اسعار العملات واستخدنا سترنق للمفتاح لانو رمز العملة نص ودبل للقيمية لان سعر الصرف ممكن يحتوي على رموز عشرية 
        public Dictionary<string, double> Rates { get; set; }
    }
}
