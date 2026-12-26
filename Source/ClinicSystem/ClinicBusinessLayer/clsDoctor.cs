using ClinicDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace ClinicBusinessLayer
{
    public class clsDoctor : clsUser
    {
        public int Doctor_ID { get; set; }
        public string Doctor_Specialty { get; set; }

        public clsDoctor() : base()
        {
            Doctor_ID = -1;
            Doctor_Specialty = "";
        }

        public clsDoctor(int User_ID,string User_Name,string User_Password,string User_Type,
               string User_FirstName,string User_LastName,string User_PhoneNumber,int Doctor_ID,
               string Doctor_Specialty) : base(User_ID,User_Name,User_Password,User_Type,User_FirstName, 
                                                User_LastName,User_PhoneNumber)
        {
            this.Doctor_ID = Doctor_ID;
            this.Doctor_Specialty = Doctor_Specialty;
        }

        public clsDoctor(int Doctor_ID,string Doctor_Specialty,int User_ID)
        {
            this.Doctor_ID = Doctor_ID;
            this.Doctor_Specialty = Doctor_Specialty;
            this.User_ID = User_ID;
        }

        public static DataTable GetAllDoctorsName()
        {
            return clsUserDataAccess.GetAllDoctorsName();
        }

        public static DataTable GetAllDoctors()
        {
            return clsUserDataAccess.GetAllDoctors();
        }

        public static clsDoctor FindDoctorByID(int Doctor_ID)
        {
            DataTable dt = clsUserDataAccess.FindDoctorByID(Doctor_ID);

            if (dt.Rows.Count == 0)
                return null;

            DataRow row = dt.Rows[0];

            return new clsDoctor(                
                Convert.ToInt32(row["Doctor_ID"]),
                row["Doctor_Specialty"].ToString(),
                Convert.ToInt32(row["User_ID"])
            );
        }
    }
}
