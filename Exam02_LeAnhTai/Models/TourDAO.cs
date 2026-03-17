using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Exam_HoTen.Models
{
    public class TourDAO : DataProvider
    {
        public List<Tour> getAll()
        {
            var ds = new List<Tour>();
            using (SqlConnection conn = getConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("select * from Tour", conn))
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        Tour tour = new Tour
                        {
                            MaTour = int.Parse(rd["matour"].ToString()),
                            TenTour = rd["tentour"].ToString(),
                            ChuongTrinh = rd["chuongtrinh"].ToString(),
                            SoNgay = int.Parse(rd["songay"].ToString()),
                            Dongia = int.Parse(rd["dongia"].ToString()),
                            MDD = int.Parse(rd["mdd"].ToString()),
                            Hinh = rd["hinh"].ToString()
                        };
                        ds.Add(tour);
                    }
                }
            }
            return ds;
        }

        public List<Tour> getByDiaDiem(int mdd)
        {
            var ds = new List<Tour>();
            using (SqlConnection conn = getConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("select * from Tour where mdd=@mdd", conn))
                {
                    cmd.Parameters.AddWithValue("@mdd", mdd);
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            Tour tour = new Tour
                            {
                                MaTour = int.Parse(rd["matour"].ToString()),
                                TenTour = rd["tentour"].ToString(),
                                ChuongTrinh = rd["chuongtrinh"].ToString(),
                                SoNgay = int.Parse(rd["songay"].ToString()),
                                Dongia = int.Parse(rd["dongia"].ToString()),
                                MDD = int.Parse(rd["mdd"].ToString()),
                                Hinh = rd["hinh"].ToString()
                            };
                            ds.Add(tour);
                        }
                    }
                }
            }
            return ds;
        }

        public List<Tour> getTheoTen(string tentour)
        {
            var ds = new List<Tour>();
            using (SqlConnection conn = getConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("select * from Tour where tentour like @tentour", conn))
                {
                    cmd.Parameters.AddWithValue("@tentour", "%" + tentour + "%");
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            Tour tour = new Tour
                            {
                                MaTour = int.Parse(rd["matour"].ToString()),
                                TenTour = rd["tentour"].ToString(),
                                ChuongTrinh = rd["chuongtrinh"].ToString(),
                                SoNgay = int.Parse(rd["songay"].ToString()),
                                Dongia = int.Parse(rd["dongia"].ToString()),
                                MDD = int.Parse(rd["mdd"].ToString()),
                                Hinh = rd["hinh"].ToString()
                            };
                            ds.Add(tour);
                        }
                    }
                }
            }
            return ds;
        }

        public Tour getByMaTour(int maTour)
        {
            using (SqlConnection conn = getConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("select * from Tour where MaTour=@maTour", conn))
                {
                    cmd.Parameters.AddWithValue("@maTour", maTour);
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        if (!rd.Read()) return null;
                        return new Tour
                        {
                            MaTour = int.Parse(rd["matour"].ToString()),
                            TenTour = rd["tentour"].ToString(),
                            ChuongTrinh = rd["chuongtrinh"].ToString(),
                            SoNgay = int.Parse(rd["songay"].ToString()),
                            Dongia = int.Parse(rd["dongia"].ToString()),
                            MDD = int.Parse(rd["mdd"].ToString()),
                            Hinh = rd["hinh"].ToString()
                        };
                    }
                }
            }
        }

        public int Update(Tour item)
        {
            try
            {
                using (SqlConnection conn = getConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("update tour set dongia=@dongia, songay=@songay where matour=@matour", conn))
                    {
                        cmd.Parameters.AddWithValue("@matour", item.MaTour);
                        cmd.Parameters.AddWithValue("@dongia", item.Dongia);
                        cmd.Parameters.AddWithValue("@songay", item.SoNgay);
                        return cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception)
            {
                return 0;
            }
        }

        public int Delete(Tour item)
        {
            using (SqlConnection conn = getConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("delete from tour where matour=@matour", conn))
                {
                    cmd.Parameters.AddWithValue("@matour", item.MaTour);
                    return cmd.ExecuteNonQuery();
                }
            }
        }
        public int Insert(Tour item)
        {
            using (SqlConnection conn = getConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("insert into Tour(tentour,chuongtrinh,songay," +
                    "dongia,mdd,hinh) values(@tentour,@chuongtrinh,@songay,@dongia,@mdd,@hinh)", conn))
                {
                    cmd.Parameters.AddWithValue("@tentour", item.TenTour);
                    cmd.Parameters.AddWithValue("@chuongtrinh", item.ChuongTrinh);
                    cmd.Parameters.AddWithValue("@songay", item.SoNgay);
                    cmd.Parameters.AddWithValue("@dongia", item.Dongia);
                    cmd.Parameters.AddWithValue("@mdd", item.MDD);
                    cmd.Parameters.AddWithValue("@hinh", item.Hinh);
                    return cmd.ExecuteNonQuery();
                }
            }
        }
       
    }
}