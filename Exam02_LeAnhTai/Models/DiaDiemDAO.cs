using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Exam_HoTen.Models
{
    public class DiaDiemDAO : DataProvider
    {
        public List<DiaDiem> getAll()
        {
            var ds = new List<DiaDiem>();
            using (SqlConnection conn = getConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("select * from diadiem", conn))
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        ds.Add(new DiaDiem
                        {
                            MDD = int.Parse(rd["mdd"].ToString()),
                            TenDiaDiem = rd["tendiadiem"].ToString()
                        });
                    }
                }
            }
            return ds;
        }
    }
}