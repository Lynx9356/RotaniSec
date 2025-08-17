using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class DataModel
    {
        SqlConnection con; SqlCommand cmd;
        public DataModel()
        {
            con = new SqlConnection(ConnectionStrings.ConStr);
            cmd = con.CreateCommand();
        }
        #region Kategori İşlemleri
        public List<Kategoriler> KategoriListele()
        {
            try
            {
                List<Kategoriler> kategoriler = new List<Kategoriler>();
                cmd.CommandText = "SELECT * FROM Kategoriler";
                cmd.Parameters.Clear();
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Kategoriler k = new Kategoriler();
                    k.ID = reader.GetInt32(0);
                    k.Isim = reader.GetString(1);
                    k.Foto = reader.GetString(2);
                    k.Durum = reader.GetBoolean(3);
                    k.DurumStr = reader.GetBoolean(3) ? "<label style='color:green'>Aktif</label>" : "<label style='color:red'>Pasif</label>";
                    kategoriler.Add(k);
                }
                return kategoriler;
            }
            catch
            {

                return null;
            }
            finally
            {
                con.Close();
            }
        }
        public List<Kategoriler> AktifKategoriListele()
        {
            try
            {
                List<Kategoriler> kategoriler = new List<Kategoriler>();
                cmd.CommandText = "SELECT * FROM Kategoriler WHERE Durum=1";
                cmd.Parameters.Clear();
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Kategoriler k = new Kategoriler();
                    k.ID = reader.GetInt32(0);
                    k.Isim = reader.GetString(1);
                    k.Foto = reader.GetString(2);
                    k.Durum = reader.GetBoolean(3);
                    k.DurumStr = reader.GetBoolean(3) ? "<label style='color:green'>Aktif</label>" : "<label style='color:red'>Pasif</label>";
                    kategoriler.Add(k);
                }
                return kategoriler;
            }
            catch
            {

                return null;
            }
            finally
            {
                con.Close();
            }
        }
        public Kategoriler KategoriGetir(int id)
        {
            try
            {
                cmd.CommandText = "SELECT * FROM Kategoriler WHERE ID=@id";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                Kategoriler k = new Kategoriler();
                while (reader.Read())
                {
                    k.ID = reader.GetInt32(0);
                    k.Isim = reader.GetString(1);
                    k.Foto = reader.GetString(2);
                    k.Durum = reader.GetBoolean(3);
                    k.DurumStr = reader.GetBoolean(3) ? "<label style='color=green'>Aktif</label>" : "<label style='color=red'>Pasif</label>";
                }
                return k;
            }
            catch
            {

                return null;
            }
            finally
            {
                con.Close();
            }
        }
        public bool KategoriDurumDegis(int id)
        {
            try
            {
                Kategoriler k = KategoriGetir(id);
                if (k.Durum)
                {
                    cmd.CommandText = "UPDATE Kategoriler SET Durum=0 WHERE ID=@id";
                }
                else
                {
                    cmd.CommandText = "UPDATE Kategoriler SET Durum=1 WHERE ID=@id";
                }
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {

                return false;
            }
            finally
            {
                con.Close();
            }
        }
        public bool KategoriEkle(Kategoriler k)
        {
            try
            {
                cmd.CommandText = "INSERT INTO Kategoriler(Isim,Foto,Durum) VALUES(@isim,@foto,@durum)";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@isim", k.Isim);
                cmd.Parameters.AddWithValue("@foto", k.Foto);
                cmd.Parameters.AddWithValue("@durum", k.Durum);
                con.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                con.Close();
            }
        }
        public bool KategoriGuncelle(Kategoriler k)
        {
            try
            {
                cmd.CommandText = "UPDATE Kategoriler SET Isim = @isim,Foto = @foto WHERE ID = @id";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@isim", k.Isim);
                cmd.Parameters.AddWithValue("@foto", k.Foto);
                cmd.Parameters.AddWithValue("@id", k.ID);
                con.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {

                return false;
            }
            finally
            {
                con.Close();
            }
        }
        #endregion
        #region Kullanıcı Tür İşlemleri
        public List<KullaniciTur> KullanıcıTurListele()
        {
            try
            {
                List<KullaniciTur> kullanıcıTur = new List<KullaniciTur>();
                cmd.CommandText = "SELECT * FROM KullaniciTur";
                cmd.Parameters.Clear();
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    KullaniciTur k = new KullaniciTur();
                    k.ID = reader.GetInt32(0);
                    k.Isim = reader.GetString(1);
                    kullanıcıTur.Add(k);
                }
                return kullanıcıTur;
            }
            catch
            {

                return null;
            }
            finally
            {
                con.Close();
            }
        }
        #endregion
        #region İl İşlemleri
        public List<Iller> IlListele()
        {
            try
            {
                List<Iller> iller = new List<Iller>();
                cmd.CommandText = "SELECT * FROM Iller";
                cmd.Parameters.Clear();
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Iller ı = new Iller();
                    ı.ID = reader.GetInt32(0);
                    ı.Isim = reader.GetString(1);
                    ı.Foto = reader.GetString(2);
                    ı.Durum = reader.GetBoolean(3);
                    ı.DurumStr = reader.GetBoolean(3) ? "<label style='color:green'>Aktif</label>" : "<label style='color:red'>Pasif</label>";
                    iller.Add(ı);
                }
                return iller;
            }
            catch
            {

                return null;
            }
            finally
            {
                con.Close();
            }
        }
        public List<Iller> AktifIlListele()
        {
            try
            {
                List<Iller> iller = new List<Iller>();
                cmd.CommandText = "SELECT * FROM Iller WHERE Durum=1";
                cmd.Parameters.Clear();
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Iller ı = new Iller();
                    ı.ID = reader.GetInt32(0);
                    //ı.MenuId = "I" + reader.GetInt32(0); session type için farklı bir yöntem
                    ı.Isim = reader.GetString(1);
                    ı.Foto = reader.GetString(2);
                    ı.Durum = reader.GetBoolean(3);
                    ı.DurumStr = reader.GetBoolean(3) ? "<label style='color:green'>Aktif</label>" : "<label style='color:red'>Pasif</label>";
                    iller.Add(ı);
                }
                return iller;
            }
            catch
            {

                return null;
            }
            finally
            {
                con.Close();
            }
        }
        public Iller IlGetir(int id)
        {
            try
            {
                cmd.CommandText = "SELECT * FROM Iller WHERE ID=@id";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                Iller ı = new Iller();
                while (reader.Read())
                {
                    ı.ID = reader.GetInt32(0);
                    ı.Isim = reader.GetString(1);
                    ı.Foto = reader.GetString(2);
                    ı.Durum = reader.GetBoolean(3);
                    ı.DurumStr = reader.GetBoolean(3) ? "<label style='color=green'>Aktif</label>" : "<label style='color=red'>Pasif</label>";
                }
                return ı;
            }
            catch
            {

                return null;
            }
            finally
            {
                con.Close();
            }
        }
        public bool IllerDurumDegis(int id)
        {
            try
            {
                Iller ı = IlGetir(id);
                if (ı.Durum)
                {
                    cmd.CommandText = "UPDATE Iller SET Durum=0 WHERE ID=@id";
                }
                else
                {
                    cmd.CommandText = "UPDATE Iller SET Durum=1 WHERE ID=@id";
                }
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {

                return false;
            }
            finally
            {
                con.Close();
            }
        }
        public bool IlEkle(Iller ı)
        {
            try
            {
                cmd.CommandText = "INSERT INTO Iller(Isim,Foto,Durum) VALUES(@isim,@foto,@durum)";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@isim", ı.Isim);
                cmd.Parameters.AddWithValue("@foto", ı.Foto);
                cmd.Parameters.AddWithValue("@durum", ı.Durum);
                con.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                con.Close();
            }
        }
        public bool IlGuncelle(Iller ı)
        {
            try
            {
                cmd.CommandText = "UPDATE Iller SET Isim = @isim,Foto = @foto WHERE ID = @id";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@isim", ı.Isim);
                cmd.Parameters.AddWithValue("@foto", ı.Foto);
                cmd.Parameters.AddWithValue("@id", ı.ID);
                con.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {

                return false;
            }
            finally
            {
                con.Close();
            }
        }
        #endregion
        #region Kullanıcı İşlemleri
        public List<Kullanicilar> KullaniciListele()
        {
            try
            {
                List<Kullanicilar> kullanıcılar = new List<Kullanicilar>();
                cmd.CommandText = "SELECT k.ID,k.Isim,k.Soyisim,k.KullaniciAdi,k.Sifre,k.KullaniciTurID,kt.Isim,k.Durum FROM Kullanicilar AS k JOIN KullaniciTur AS kt ON kt.ID = k.KullaniciTurID";
                cmd.Parameters.Clear();
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Kullanicilar k = new Kullanicilar();
                    k.ID = reader.GetInt32(0);
                    k.Isim = reader.GetString(1);
                    k.Soyisim = reader.GetString(2);
                    k.KullaniciAdi = reader.GetString(3);
                    k.Sifre = reader.GetString(4);
                    k.KullaniciTurID = reader.GetInt32(5);
                    k.KullaniciTurStr = reader.GetString(6);
                    k.Durum = reader.GetBoolean(7);
                    k.DurumStr = reader.GetBoolean(7) ? "<label style='color:green'>Aktif</label>" : "<label style='color:red'>Pasif</label>";
                    kullanıcılar.Add(k);
                }
                return kullanıcılar;
            }
            catch
            {

                return null;
            }
            finally
            {
                con.Close();
            }
        }
        public Kullanicilar KullaniciGetir(int id)
        {
            try
            {
                cmd.CommandText = "SELECT k.ID,k.Isim,k.Soyisim,k.KullaniciAdi,k.Sifre,k.KullaniciTurID,kt.Isim,k.Durum FROM Kullanicilar AS k JOIN KullaniciTur AS kt ON kt.ID = k.KullaniciTurID WHERE k.ID=@id";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                Kullanicilar k = new Kullanicilar();
                while (reader.Read())
                {

                    k.ID = reader.GetInt32(0);
                    k.Isim = reader.GetString(1);
                    k.Soyisim = reader.GetString(2);
                    k.KullaniciAdi = reader.GetString(3);
                    k.Sifre = reader.GetString(4);
                    k.KullaniciTurID = reader.GetInt32(5);
                    k.KullaniciTurStr = reader.GetString(6);
                    k.Durum = reader.GetBoolean(7);
                    k.DurumStr = reader.GetBoolean(7) ? "<label style='color:green'>Aktif</label>" : "<label style='color:red'>Pasif</label>";
                }
                return k;
            }
            catch
            {

                return null;
            }
            finally
            {
                con.Close();
            }
        }
        public bool KullaniciDurumDegis(int id)
        {
            try
            {
                Kullanicilar k = KullaniciGetir(id);
                if (k.Durum)
                {
                    cmd.CommandText = "UPDATE Kullanicilar SET Durum=0 WHERE ID=@id";
                }
                else
                {
                    cmd.CommandText = "UPDATE Kullanicilar SET Durum=1 WHERE ID=@id";
                }
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {

                return false;
            }
            finally
            {
                con.Close();
            }
        }
        public bool KullaniciEkle(Kullanicilar k)
        {
            try
            {
                cmd.CommandText = "INSERT INTO Kullanicilar(Isim,Soyisim,KullaniciAdi,Sifre,KullaniciTurID,Durum) VALUES(@isim,@soyisim,@kuladi,@sifre,@kulTurId,@durum)";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@isim", k.Isim);
                cmd.Parameters.AddWithValue("@soyisim", k.Soyisim);
                cmd.Parameters.AddWithValue("@kuladi", k.KullaniciAdi);
                cmd.Parameters.AddWithValue("@sifre", k.Sifre);
                cmd.Parameters.AddWithValue("@kulTurId", k.KullaniciTurID);
                cmd.Parameters.AddWithValue("@durum", k.Durum);
                con.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {

                return false;
            }
            finally
            {
                con.Close();
            }
        }
        public bool KullaniciGuncelle(Kullanicilar k)
        {
            try
            {
                cmd.CommandText = "UPDATE Kullanicilar SET Isim = @isim,Soyisim = @soyisim,KullaniciAdi = @kuladi,Sifre = @sifre,KullaniciTurID = @kulturid,Durum = @durum WHERE ID = @id";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@isim", k.Isim);
                cmd.Parameters.AddWithValue("@soyisim", k.Soyisim);
                cmd.Parameters.AddWithValue("@kuladi", k.KullaniciAdi);
                cmd.Parameters.AddWithValue("@sifre", k.Sifre);
                cmd.Parameters.AddWithValue("@kulturid", k.KullaniciTurID);
                cmd.Parameters.AddWithValue("@durum", k.Durum);
                cmd.Parameters.AddWithValue("@id", k.ID);
                con.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {

                return false;
            }
            finally
            {
                con.Close();
            }
        }
        #endregion
        #region Yer İşlemleri
        public List<Yerler> YerListele()
        {
            try
            {
                List<Yerler> yerler = new List<Yerler>();
                cmd.CommandText = "SELECT y.ID,y.Isim,y.KategoriID,k.Isim,y.IlID,i.Isim,y.Ozet,y.Detay,y.Foto,y.Durum FROM Yerler AS y JOIN Kategoriler AS k ON k.ID=y.KategoriID JOIN Iller AS i ON i.ID=y.IlID";
                cmd.Parameters.Clear();
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Yerler y = new Yerler();
                    y.ID = reader.GetInt32(0);
                    y.Isim = reader.GetString(1);
                    y.KategoriID = reader.GetInt32(2);
                    y.KategoriStr = reader.GetString(3);
                    y.IlID = reader.GetInt32(4);
                    y.IlStr = reader.GetString(5);
                    y.Ozet = reader.GetString(6);
                    y.Detay = reader.GetString(7);
                    y.Foto = reader.GetString(8);
                    y.Durum = reader.GetBoolean(9);
                    y.DurumStr = reader.GetBoolean(9) ? "<label style='color:green'>Aktif</label>" : "<label style='color:red'>Pasif</label>";
                    yerler.Add(y);
                }
                return yerler;
            }
            catch
            {

                return null;
            }
            finally
            {
                con.Close();
            }
        }
        public List<Yerler> AktifYerListele()
        {
            try
            {
                List<Yerler> yerler = new List<Yerler>();
                cmd.CommandText = "SELECT y.ID,y.Isim,y.KategoriID,k.Isim,y.IlID,i.Isim,y.Ozet,y.Detay,y.Foto,y.Durum FROM Yerler AS y JOIN Kategoriler AS k ON k.ID=y.KategoriID JOIN Iller AS i ON i.ID=y.IlID WHERE y.Durum=1";
                cmd.Parameters.Clear();
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Yerler y = new Yerler();
                    y.ID = reader.GetInt32(0);
                    y.Isim = reader.GetString(1);
                    y.KategoriID = reader.GetInt32(2);
                    y.KategoriStr = reader.GetString(3);
                    y.IlID = reader.GetInt32(4);
                    y.IlStr = reader.GetString(5);
                    y.Ozet = reader.GetString(6);
                    y.Detay = reader.GetString(7);
                    y.Foto = reader.GetString(8);
                    y.Durum = reader.GetBoolean(9);
                    y.DurumStr = reader.GetBoolean(9) ? "<label style='color:green'>Aktif</label>" : "<label style='color:red'>Pasif</label>";
                    yerler.Add(y);
                }
                return yerler;
            }
            catch
            {

                return null;
            }
            finally
            {
                con.Close();
            }
        }
        public List<Yerler> IleGoreAktifYerListele(int id)
        {
            try
            {
                List<Yerler> yerler = new List<Yerler>();
                cmd.CommandText = "SELECT y.ID,y.Isim,y.KategoriID,k.Isim,y.IlID,i.Isim,y.Ozet,y.Detay,y.Foto,y.Durum FROM Yerler AS y JOIN Kategoriler AS k ON k.ID=y.KategoriID JOIN Iller AS i ON i.ID=y.IlID WHERE y.Durum=1 AND y.IlID=@ilid";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@ilid", id);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Yerler y = new Yerler();
                    y.ID = reader.GetInt32(0);
                    y.Isim = reader.GetString(1);
                    y.KategoriID = reader.GetInt32(2);
                    y.KategoriStr = reader.GetString(3);
                    y.IlID = reader.GetInt32(4);
                    y.IlStr = reader.GetString(5);
                    y.Ozet = reader.GetString(6);
                    y.Detay = reader.GetString(7);
                    y.Foto = reader.GetString(8);
                    y.Durum = reader.GetBoolean(9);
                    y.DurumStr = reader.GetBoolean(9) ? "<label style='color:green'>Aktif</label>" : "<label style='color:red'>Pasif</label>";
                    yerler.Add(y);
                }
                return yerler;
            }
            catch
            {

                return null;
            }
            finally
            {
                con.Close();
            }
        }
        public List<Yerler> KategoriyeGoreAktifYerListele(int id)
        {
            try
            {
                List<Yerler> yerler = new List<Yerler>();
                cmd.CommandText = "SELECT y.ID,y.Isim,y.KategoriID,k.Isim,y.IlID,i.Isim,y.Ozet,y.Detay,y.Foto,y.Durum FROM Yerler AS y JOIN Kategoriler AS k ON k.ID=y.KategoriID JOIN Iller AS i ON i.ID=y.IlID WHERE y.Durum=1 AND y.KategoriID=@kid";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@kid", id);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Yerler y = new Yerler();
                    y.ID = reader.GetInt32(0);
                    y.Isim = reader.GetString(1);
                    y.KategoriID = reader.GetInt32(2);
                    y.KategoriStr = reader.GetString(3);
                    y.IlID = reader.GetInt32(4);
                    y.IlStr = reader.GetString(5);
                    y.Ozet = reader.GetString(6);
                    y.Detay = reader.GetString(7);
                    y.Foto = reader.GetString(8);
                    y.Durum = reader.GetBoolean(9);
                    y.DurumStr = reader.GetBoolean(9) ? "<label style='color:green'>Aktif</label>" : "<label style='color:red'>Pasif</label>";
                    yerler.Add(y);
                }
                return yerler;
            }
            catch
            {

                return null;
            }
            finally
            {
                con.Close();
            }
        }
        public Yerler YerGetir(int id)
        {
            try
            {
                cmd.CommandText = "SELECT y.ID,y.Isim,y.KategoriID,k.Isim,y.IlID,i.Isim,y.Ozet,y.Detay,y.Foto,y.Durum FROM Yerler AS y JOIN Kategoriler AS k ON k.ID=y.KategoriID JOIN Iller AS i ON i.ID=y.IlID WHERE y.ID=@id";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                Yerler y = new Yerler();
                while (reader.Read())
                {
                    y.ID = reader.GetInt32(0);
                    y.Isim = reader.GetString(1);
                    y.KategoriID = reader.GetInt32(2);
                    y.KategoriStr = reader.GetString(3);
                    y.IlID = reader.GetInt32(4);
                    y.IlStr = reader.GetString(5);
                    y.Ozet = reader.GetString(6);
                    y.Detay = reader.GetString(7);
                    y.Foto = reader.GetString(8);
                    y.Durum = reader.GetBoolean(9);
                    y.DurumStr = reader.GetBoolean(9) ? "<label style='color:green'>Aktif</label>" : "<label style='color:red'>Pasif</label>";
                }
                return y;
            }
            catch
            {

                return null;
            }
            finally
            {
                con.Close();
            }
        }
        public bool YerDurumGetir(int id)
        {
            try
            {
                Yerler y = YerGetir(id);
                if (y.Durum)
                {
                    cmd.CommandText = "UPDATE Yerler SET Durum=0 WHERE ID=@id";
                }
                else
                {
                    cmd.CommandText = "UPDATE Yerler SET Durum=1 WHERE ID=@id";
                }
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {

                return false;
            }
            finally
            {
                con.Close();
            }
        }
        public bool YerEkle(Yerler y)
        {
            try
            {
                cmd.CommandText = "INSERT INTO Yerler(Isim,KategoriID,IlID,Ozet,Detay,Foto,Durum) VALUES(@isim,@kategori,@il,@özet,@detay,@foto,@durum)";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@isim", y.Isim);
                cmd.Parameters.AddWithValue("@kategori", y.KategoriID);
                cmd.Parameters.AddWithValue("@il", y.IlID);
                cmd.Parameters.AddWithValue("@özet", y.Ozet);
                cmd.Parameters.AddWithValue("@detay", y.Detay);
                cmd.Parameters.AddWithValue("@foto", y.Foto);
                cmd.Parameters.AddWithValue("@durum", y.Durum);
                con.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {

                return false;
            }
            finally
            {
                con.Close();
            }
        }
        public bool YerGuncelle(Yerler y)
        {
            try
            {
                cmd.CommandText = "UPDATE Yerler SET Isim=@isim,KategoriID=@kategori,IlID=@il,Ozet=@ozet,Detay=@detay,Foto=@foto WHERE ID=@id";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@isim", y.Isim);
                cmd.Parameters.AddWithValue("@kategori", y.KategoriID);
                cmd.Parameters.AddWithValue("@il", y.IlID);
                cmd.Parameters.AddWithValue("@ozet", y.Ozet);
                cmd.Parameters.AddWithValue("@detay", y.Detay);
                cmd.Parameters.AddWithValue("@foto", y.Foto);
                cmd.Parameters.AddWithValue("@id", y.ID);
                con.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {

                return false;
            }
            finally
            {
                con.Close();
            }
        }
        #endregion
        #region Yorum İşlemleri
        public List<Yorumlar> YorumListele()
        {
            try
            {
                List<Yorumlar> yorumlar = new List<Yorumlar>();
                cmd.CommandText = "SELECT y.ID,k.ID,k.KullaniciAdi,yer.ID,yer.Isim,y.Icerik,y.Durum FROM Yorumlar AS y JOIN Kullanicilar AS k ON k.ID=y.KullaniciID JOIN Yerler AS yer ON yer.ID=y.YerID";
                cmd.Parameters.Clear();
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Yorumlar y = new Yorumlar();
                    y.ID = reader.GetInt32(0);
                    y.KullaniciID = reader.GetInt32(1);
                    y.KullaniciStr = reader.GetString(2);
                    y.YerID = reader.GetInt32(3);
                    y.YerStr = reader.GetString(4);
                    y.Icerik = reader.GetString(5);
                    y.Durum = reader.GetBoolean(6);
                    y.DurumStr = reader.GetBoolean(6) ? "<label style='color:green'>Aktif</label>" : "<label style='color:red'>Pasif</label>";
                    yorumlar.Add(y);
                }
                return yorumlar;
            }
            catch
            {

                return null;
            }
            finally
            {
                con.Close();
            }
        }
        public List<Yorumlar> YorumListele(bool yorum)
        {
            try
            {
                List<Yorumlar> yorumlar = new List<Yorumlar>();
                cmd.CommandText = "SELECT y.ID,k.ID,k.KullaniciAdi,yer.ID,yer.Isim,y.Icerik,y.Durum FROM Yorumlar AS y JOIN Kullanicilar AS k ON k.ID=y.KullaniciID JOIN Yerler AS yer ON yer.ID=y.YerID WHERE y.Durum=@durum";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@durum", yorum);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Yorumlar y = new Yorumlar();
                    y.ID = reader.GetInt32(0);
                    y.KullaniciID = reader.GetInt32(1);
                    y.KullaniciStr = reader.GetString(2);
                    y.YerID = reader.GetInt32(3);
                    y.YerStr = reader.GetString(4);
                    y.Icerik = reader.GetString(5);
                    y.Durum = reader.GetBoolean(6);
                    y.DurumStr = reader.GetBoolean(6) ? "<label style='color:green'>Aktif</label>" : "<label style='color:red'>Pasif</label>";
                    yorumlar.Add(y);
                }
                return yorumlar;
            }
            catch
            {

                return null;
            }
            finally
            {
                con.Close();
            }
        }
        public List<Yorumlar> YorumListele(bool yorum,int id)
        {
            try
            {
                List<Yorumlar> yorumlar = new List<Yorumlar>();
                cmd.CommandText = "SELECT y.ID,k.ID,k.KullaniciAdi,yer.ID,yer.Isim,y.Icerik,y.Durum FROM Yorumlar AS y JOIN Kullanicilar AS k ON k.ID=y.KullaniciID JOIN Yerler AS yer ON yer.ID=y.YerID WHERE y.Durum=@durum AND yer.ID=@id";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@durum", yorum);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Yorumlar y = new Yorumlar();
                    y.ID = reader.GetInt32(0);
                    y.KullaniciID = reader.GetInt32(1);
                    y.KullaniciStr = reader.GetString(2);
                    y.YerID = reader.GetInt32(3);
                    y.YerStr = reader.GetString(4);
                    y.Icerik = reader.GetString(5);
                    y.Durum = reader.GetBoolean(6);
                    y.DurumStr = reader.GetBoolean(6) ? "<label style='color:green'>Aktif</label>" : "<label style='color:red'>Pasif</label>";
                    yorumlar.Add(y);
                }
                return yorumlar;
            }
            catch
            {

                return null;
            }
            finally
            {
                con.Close();
            }
        }
        public Yorumlar YorumGetir(int id)
        {
            try
            {
                cmd.CommandText = "SELECT y.ID,k.ID,k.Isim,yer.ID,yer.Isim,y.Icerik,y.Durum FROM Yorumlar AS y JOIN Kullanicilar AS k ON k.ID=y.KullaniciID JOIN Yerler AS yer ON yer.ID=y.YerID WHERE y.ID=@id";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                Yorumlar y = new Yorumlar();
                while (reader.Read())
                {
                    y.ID = reader.GetInt32(0);
                    y.KullaniciID = reader.GetInt32(1);
                    y.KullaniciStr = reader.GetString(2);
                    y.YerID = reader.GetInt32(3);
                    y.YerStr = reader.GetString(4);
                    y.Icerik = reader.GetString(5);
                    y.Durum = reader.GetBoolean(6);
                    y.DurumStr = reader.GetBoolean(6) ? "<label style='color:green'>Aktif</label>" : "<label style='color:red'>Pasif</label>";
                }
                return y;
            }
            catch
            {
                return null;
            }
            finally
            {
                con.Close();
            }
        }
        public bool YorumDurumDegis(int id)
        {
            try
            {
                Yorumlar y = YorumGetir(id);
                if (y.Durum)
                {
                    cmd.CommandText = "UPDATE Yorumlar SET Durum=0 WHERE ID=@id";
                }
                else
                {
                    cmd.CommandText = "UPDATE Yorumlar SET Durum=1 WHERE ID=@id";
                }
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {

                return false;
            }
            finally
            {
                con.Close();
            }
        }
        public bool YorumEkle(Yorumlar yor)
        {
            try
            {
                cmd.CommandText = "INSERT INTO Yorumlar (KullaniciID,YerID,Icerik,Durum) VALUES (@kullanıcıid,@yerid,@icerik,@durum)";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@kullanıcıid", yor.KullaniciID);
                cmd.Parameters.AddWithValue("@yerid", yor.YerID);
                cmd.Parameters.AddWithValue("@icerik", yor.Icerik);
                cmd.Parameters.AddWithValue("@durum", yor.Durum);
                con.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {

                return false;
            }
            finally
            {
                con.Close();
            }
        }
        #endregion
        #region Giriş İşlemleri
        public Kullanicilar AdminGetir(string kullaniciadi, string sifre)
        {
            try
            {
                cmd.CommandText = "SELECT COUNT(*) FROM Kullanicilar WHERE KullaniciAdi=@kullanıcıAdı AND Sifre=@şifre";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@kullanıcıAdı", kullaniciadi);
                cmd.Parameters.AddWithValue("@şifre", sifre);
                con.Open();
                int sayi = Convert.ToInt32(cmd.ExecuteScalar());
                if (sayi > 0)
                {
                    cmd.CommandText = "SELECT k.ID,k.Isim,k.Soyisim,k.KullaniciAdi,k.Sifre,k.KullaniciTurID,kt.Isim,k.Durum FROM Kullanicilar AS k JOIN KullaniciTur AS kt ON kt.ID = k.KullaniciTurID WHERE k.KullaniciAdi=@kullaniciAdi AND k.Sifre=@sifre";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@kullaniciAdi", kullaniciadi);
                    cmd.Parameters.AddWithValue("@sifre", sifre);
                    //con.Open(); SAKIN TEKRARDAN AÇMA!!!!!!
                    SqlDataReader reader = cmd.ExecuteReader();
                    Kullanicilar k = new Kullanicilar();
                    while (reader.Read())
                    {

                        k.ID = reader.GetInt32(0);
                        k.Isim = reader.GetString(1);
                        k.Soyisim = reader.GetString(2);
                        k.KullaniciAdi = reader.GetString(3);
                        k.Sifre = reader.GetString(4);
                        k.KullaniciTurID = reader.GetInt32(5);
                        k.KullaniciTurStr = reader.GetString(6);
                        k.Durum = reader.GetBoolean(7);
                        k.DurumStr = reader.GetBoolean(7) ? "<label style='color:green'>Aktif</label>" : "<label style='color:red'>Pasif</label>";
                    }
                    if (k.KullaniciTurID == 1)
                    {
                        return k;
                    }
                    else
                    {
                        return null;
                    }
                }
                else
                {
                    return null;
                }
            }
            catch
            {

                return null;
            }
            finally
            {
                con.Close();
            }
        }
        public Kullanicilar KullaniciGetir(string kullaniciadi, string sifre)
        {
            try
            {
                cmd.CommandText = "SELECT COUNT(*) FROM Kullanicilar WHERE KullaniciAdi=@kullanıcıAdı AND Sifre=@şifre";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@kullanıcıAdı", kullaniciadi);
                cmd.Parameters.AddWithValue("@şifre", sifre);
                con.Open();
                int sayi = Convert.ToInt32(cmd.ExecuteScalar());
                if (sayi > 0)
                {
                    cmd.CommandText = "SELECT k.ID,k.Isim,k.Soyisim,k.KullaniciAdi,k.Sifre,k.KullaniciTurID,kt.Isim,k.Durum FROM Kullanicilar AS k JOIN KullaniciTur AS kt ON kt.ID = k.KullaniciTurID WHERE k.KullaniciAdi=@kullaniciAdi AND k.Sifre=@sifre";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@kullaniciAdi", kullaniciadi);
                    cmd.Parameters.AddWithValue("@sifre", sifre);
                    //con.Open(); SAKIN TEKRARDAN AÇMA!!!!!!
                    SqlDataReader reader = cmd.ExecuteReader();
                    Kullanicilar k = new Kullanicilar();
                    while (reader.Read())
                    {

                        k.ID = reader.GetInt32(0);
                        k.Isim = reader.GetString(1);
                        k.Soyisim = reader.GetString(2);
                        k.KullaniciAdi = reader.GetString(3);
                        k.Sifre = reader.GetString(4);
                        k.KullaniciTurID = reader.GetInt32(5);
                        k.KullaniciTurStr = reader.GetString(6);
                        k.Durum = reader.GetBoolean(7);
                        k.DurumStr = reader.GetBoolean(7) ? "<label style='color:green'>Aktif</label>" : "<label style='color:red'>Pasif</label>";
                    }
                    return k;
                }
                else
                {
                    return null;
                }
            }
            catch
            {

                return null;
            }
            finally
            {
                con.Close();
            }
        }
        #endregion
        #region Yardımcı İşlemler
        public bool VeriKontrol(string tablo, string kolon, string veri)
        {
            try
            {
                cmd.CommandText = $"SELECT COUNT(*) FROM {tablo} WHERE {kolon} = @isim";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@isim", veri);
                con.Open();
                int sayi = Convert.ToInt32(cmd.ExecuteScalar());
                if (sayi == 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            finally
            {
                con.Close();
            }
        }
        #endregion
    }
}
