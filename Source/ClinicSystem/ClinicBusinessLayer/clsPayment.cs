using ClinicDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicBusinessLayer
{
    public class clsPayment
    {
        public enum enMode { AddNew = 1, Update = 2 }
        public enMode Mode { get; set; }

        public int Payment_ID { get; set; }
        public DateTime Payment_Date { get; set; }
        public TimeSpan Payment_Time { get; set; }
        public decimal Payment_Amount { get; set; }
        public string Payment_Method { get; set; }
        public int Patient_ID { get; set; }

        public clsPayment()
        {
            this.Payment_ID = -1;
            this.Payment_Date = DateTime.Today;
            this.Payment_Time = DateTime.Now.TimeOfDay;
            this.Payment_Amount = 0;
            this.Payment_Method = "";
            this.Patient_ID = -1;

            this.Mode = enMode.AddNew;
        }

        public clsPayment(int Payment_ID, DateTime Payment_Date, TimeSpan Payment_Time, 
            decimal Payment_Amount, string Payment_Method, int Patient_ID)
        {
            this.Payment_ID = Payment_ID;
            this.Payment_Date = Payment_Date;
            this.Payment_Time = Payment_Time;
            this.Payment_Amount = Payment_Amount;
            this.Payment_Method = Payment_Method;
            this.Patient_ID = Patient_ID;

            this.Mode = enMode.Update;
        }

        private bool _AddPayment()
        {
            this.Payment_ID = clsPaymentDataAccess.AddNewPayment(this.Payment_Date, this.Payment_Time, this.Payment_Amount,
                                            this.Payment_Method, this.Patient_ID);
            return (this.Patient_ID != -1);
        }

        private bool _UpdatePayment()
        {
            return clsPaymentDataAccess.UpdatePayment(this.Payment_ID, this.Payment_Date, this.Payment_Time,
                this.Payment_Amount, this.Payment_Method, this.Patient_ID);
        }

        //public static bool DeletePayment(int Payment_ID)
        //{
        //    return clsPaymentDataAccess.DeletePayment(Payment_ID);
        //}

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddPayment())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;

                case enMode.Update:
                    return _UpdatePayment();

            }
            return false;
        }


        public static DataTable GetAllPayments()
        {
            return clsPaymentDataAccess.GetAllPayments();
        }

        public static DataTable GetAllPaymentForPatient(int Payment_ID)
        {
            return clsPaymentDataAccess.GetAllPaymentForPatient(Payment_ID);
        }

        public static decimal GetMonthlyEarnings()
        {
            return clsPaymentDataAccess.GetMonthlyEarnings();
        }

        public static decimal GetDailyEarnings()
        {
            return clsPaymentDataAccess.GetDailyEarnings();
        }

        public static DataTable GetAllPatientsFinancialSummary()
        {
            return clsPaymentDataAccess.GetAllPatientsFinancialSummary();
        }

        public static clsPayment Find(int Payment_ID)
        {
            DataTable dt = clsPaymentDataAccess.GetPaymentByID(Payment_ID);

            if (dt.Rows.Count == 0)
                return null;

            DataRow row = dt.Rows[0];

            return new clsPayment(
                 Convert.ToInt32(row["Payment_ID"]),
                 Convert.ToDateTime(row["Payment_Date"]),
                 TimeSpan.Parse(row["Payment_Time"].ToString()),
                 Convert.ToDecimal(row["Amount_Paid"].ToString()),
                 row["Payment_Method"].ToString(),
                 Convert.ToInt32(row["Patient_ID"])
            );
        }
    }
}
