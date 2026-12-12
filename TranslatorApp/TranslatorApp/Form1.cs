using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TranslatorApp
{
    public partial class Form1 : Form
    {
        private readonly CeviriServisi _ceviriServisi = new CeviriServisi();
        private readonly List<CeviriKaydi> _gecmis = new List<CeviriKaydi>();

        private ComboBox _cmbKaynakDil = null!;
        private ComboBox _cmbHedefDil = null!;
        private Button _btnDilDegistir = null!;
        private RichTextBox _rtbKaynakMetin = null!;
        private RichTextBox _rtbHedefMetin = null!;
        private Button _btnCevir = null!;
        private Button _btnTemizle = null!;
        private Button _btnGecmisKaydet = null!;
        private ListBox _lstGecmis = null!;
        private Label _lblDurum = null!;

        public Form1()
        {
            InitializeComponent();
            ArayuzuOlustur();
            DilleriYukle();
        }

        private void ArayuzuOlustur()
        {
            Text = "YMH219 - Çok Dilli Sözlük ve Çeviri Uygulaması";
            ClientSize = new Size(860, 560);
            MinimumSize = new Size(760, 500);
            StartPosition = FormStartPosition.CenterScreen;

            var lblKaynak = new Label { Text = "Kaynak Dil:", Location = new Point(16, 18), Size = new Size(75, 22) };
            _cmbKaynakDil = new ComboBox
            {
                Location = new Point(95, 15),
                Size = new Size(190, 26),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            _btnDilDegistir = new Button
            {
                Text = "⇄",
                Location = new Point(295, 14),
                Size = new Size(42, 28),
                Font = new Font("Segoe UI", 11f, FontStyle.Bold)
            };
            _btnDilDegistir.Click += (_, _) => DilleriYerDegistir();

            var lblHedef = new Label { Text = "Hedef Dil:", Location = new Point(350, 18), Size = new Size(70, 22) };
            _cmbHedefDil = new ComboBox
            {
                Location = new Point(424, 15),
                Size = new Size(190, 26),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            _btnCevir = new Button
            {
                Text = "Çevir",
                Location = new Point(630, 13),
                Size = new Size(100, 30),
                Font = new Font("Segoe UI", 10f, FontStyle.Bold)
            };
            _btnCevir.Click += async (_, _) => await CeviriIsleminiBaslatAsync();

            _btnTemizle = new Button
            {
                Text = "Temizle",
                Location = new Point(738, 13),
                Size = new Size(104, 30)
            };
            _btnTemizle.Click += (_, _) => AlanlariTemizle();

            _rtbKaynakMetin = new RichTextBox
            {
                Location = new Point(16, 54),
                Size = new Size(406, 210),
                Font = new Font("Segoe UI", 11f),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            _rtbHedefMetin = new RichTextBox
            {
                Location = new Point(436, 54),
                Size = new Size(406, 210),
                Font = new Font("Segoe UI", 11f),
                ReadOnly = true,
                BackColor = Color.FromArgb(248, 250, 252),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            var grpGecmis = new GroupBox
            {
                Text = "Çeviri Geçmişi",
                Location = new Point(16, 276),
                Size = new Size(826, 215),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            _lstGecmis = new ListBox
            {
                Location = new Point(12, 24),
                Size = new Size(802, 140),
                Font = new Font("Consolas", 9.5f),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            _lstGecmis.DoubleClick += (_, _) => SeciliGecmisiYukle();

            _btnGecmisKaydet = new Button
            {
                Text = "Geçmişi .TXT Olarak Kaydet",
                Location = new Point(12, 172),
                Size = new Size(205, 32),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };
            _btnGecmisKaydet.Click += (_, _) => GecmisiDosyayaKaydet();

            grpGecmis.Controls.AddRange(new Control[] { _lstGecmis, _btnGecmisKaydet });

            _lblDurum = new Label
            {
                Text = "Durum: Hazır",
                Location = new Point(16, 504),
                Size = new Size(826, 36),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = Color.Navy,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            Controls.AddRange(new Control[]
            {
                lblKaynak, _cmbKaynakDil, _btnDilDegistir, lblHedef, _cmbHedefDil,
                _btnCevir, _btnTemizle, _rtbKaynakMetin, _rtbHedefMetin, grpGecmis, _lblDurum
            });

            FormClosing += (_, _) => _ceviriServisi.Dispose();
        }

        private void DilleriYukle()
        {
            _cmbKaynakDil.Items.Clear();
            _cmbHedefDil.Items.Clear();

            foreach (DilSecenegi dil in CeviriServisi.VarsayilanDiller)
            {
                _cmbKaynakDil.Items.Add(dil);
                _cmbHedefDil.Items.Add(dil);
            }

            if (_cmbKaynakDil.Items.Count > 0) _cmbKaynakDil.SelectedIndex = 0; // Türkçe
            if (_cmbHedefDil.Items.Count > 1) _cmbHedefDil.SelectedIndex = 1; // İngilizce
        }

        private void DilleriYerDegistir()
        {
            int kaynakIndex = _cmbKaynakDil.SelectedIndex;
            _cmbKaynakDil.SelectedIndex = _cmbHedefDil.SelectedIndex;
            _cmbHedefDil.SelectedIndex = kaynakIndex;
        }

        private async Task CeviriIsleminiBaslatAsync()
        {
            string kaynakMetin = _rtbKaynakMetin.Text.Trim();
            if (string.IsNullOrWhiteSpace(kaynakMetin))
            {
                MessageBox.Show("Lütfen çevrilecek bir metin girin.", "Girdi Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _rtbKaynakMetin.Focus();
                return;
            }

            if (_cmbKaynakDil.SelectedItem is not DilSecenegi kaynakDil ||
                _cmbHedefDil.SelectedItem is not DilSecenegi hedefDil)
            {
                MessageBox.Show("Lütfen kaynak ve hedef dili seçin.", "Dil Seçimi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _btnCevir.Enabled = false;
            _btnDilDegistir.Enabled = false;
            _lblDurum.Text = "Durum: Çeviri isteği gönderiliyor, lütfen bekleyin...";
            _lblDurum.ForeColor = Color.DarkOrange;

            try
            {
                string sonuc = await _ceviriServisi.CevirAsync(kaynakMetin, kaynakDil.Kod, hedefDil.Kod);
                _rtbHedefMetin.Text = sonuc;

                var kayit = new CeviriKaydi
                {
                    KaynakDil = kaynakDil.Kod,
                    HedefDil = hedefDil.Kod,
                    KaynakMetin = kaynakMetin,
                    CevrilenMetin = sonuc
                };
                _gecmis.Insert(0, kayit);
                _lstGecmis.Items.Insert(0, kayit.ToString());

                _lblDurum.Text = $"Durum: Çeviri tamamlandı ({kaynakDil.Kod} -> {hedefDil.Kod}).";
                _lblDurum.ForeColor = Color.ForestGreen;
            }
            catch (Exception ex)
            {
                _lblDurum.Text = $"Hata: {ex.Message}";
                _lblDurum.ForeColor = Color.Firebrick;
                MessageBox.Show(ex.Message, "Çeviri / Ağ Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                _btnCevir.Enabled = true;
                _btnDilDegistir.Enabled = true;
            }
        }

        private void AlanlariTemizle()
        {
            _rtbKaynakMetin.Clear();
            _rtbHedefMetin.Clear();
            _lblDurum.Text = "Durum: Alanlar temizlendi.";
            _lblDurum.ForeColor = Color.Navy;
            _rtbKaynakMetin.Focus();
        }

        private void SeciliGecmisiYukle()
        {
            int idx = _lstGecmis.SelectedIndex;
            if (idx < 0 || idx >= _gecmis.Count)
                return;

            CeviriKaydi kayit = _gecmis[idx];
            _rtbKaynakMetin.Text = kayit.KaynakMetin;
            _rtbHedefMetin.Text = kayit.CevrilenMetin;
        }

        private void GecmisiDosyayaKaydet()
        {
            if (_gecmis.Count == 0)
            {
                MessageBox.Show("Kaydedilecek çeviri geçmişi bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Title = "Çeviri Geçmişini Kaydet",
                Filter = "Metin Dosyası (*.txt)|*.txt",
                FileName = "ceviri_gecmisi.txt"
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                var satirlar = new List<string>(_gecmis.Count);
                foreach (CeviriKaydi item in _gecmis)
                {
                    satirlar.Add(item.ToString());
                }

                File.WriteAllLines(dialog.FileName, satirlar, Encoding.UTF8);
                _lblDurum.Text = $"Durum: Geçmiş '{Path.GetFileName(dialog.FileName)}' dosyasına kaydedildi.";
                _lblDurum.ForeColor = Color.ForestGreen;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Dosya kaydedilirken hata oluştu:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}