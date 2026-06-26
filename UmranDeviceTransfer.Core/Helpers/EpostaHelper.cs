using System;
using System.Net.Mail;

namespace UmranDeviceTransfer.Core.Helpers
{
    public static class EpostaHelper
    {
        public static bool EPostaHelper(string emailaddress)
        {
            try
            {
                MailAddress m = new MailAddress(emailaddress);

                return true;
            }
            catch (FormatException)
            {
                return false;
            }
        }
        public static string MaskEmail(string email)
        {
            // E-posta adresindeki @ işaretini bul
            int atIndex = email.IndexOf('@');

            // E-posta adresinde @ işareti varsa
            if (atIndex != -1)
            {
                // Kullanıcı adının ilk karakterini göster
                string visiblePart = email.Substring(0, 2);

                // Geri kalan kısmını yıldızlarla gizle
                string hiddenPart = new string('*', atIndex - 1);

                // "@" işaretinden sonraki kısmı göster
                string domainPart = email.Substring(atIndex);

                // Oluşturulan parçaları birleştirerek gizlenmiş e-posta adresini oluştur
                string maskedEmail = visiblePart + hiddenPart + domainPart;

                return maskedEmail;
            }
            else
            {
                // "@" işareti bulunamazsa, e-posta adresini tamamen gizle
                return new string('*', email.Length);
            }
        }
        public static string EmailResetPassword(string icerik)
        {
            var email = @"<style>html,body { padding: 0; margin:0; }</style>
<div style=""font-family:Arial,Helvetica,sans-serif; line-height: 1.5; font-weight: normal; font-size: 15px; color: #2F3044; min-height: 100%; margin:0; padding:0; width:100%; background-color:#edf2f7"">
	<table align=""center"" border=""0"" cellpadding=""0"" cellspacing=""0"" width=""100%"" style=""border-collapse:collapse;margin:0 auto; padding:0; max-width:600px"">
		<tbody>
			<tr>
				<td align=""center"" valign=""center"" style=""text-align:center; padding: 40px"">
					<a href=""https://t-central.com.tr"" rel=""noopener"" target=""_blank""> T-Central
					</a>
				</td>
			</tr>
			<tr>
				<td align=""left"" valign=""center"">
					<div style=""text-align:left; margin: 0 20px; padding: 40px; background-color:#ffffff; border-radius: 6px"">
						<!--begin:Email content-->
						<div style=""padding-bottom: 30px; font-size: 17px;"">
							<strong>Merhaba!</strong>
						</div>
						<div style=""padding-bottom: 30px"">@Icerik</div>
						
						<div style=""border-bottom: 1px solid #eeeeee; margin: 15px 0""></div>
						<div style=""padding-bottom: 50px; word-wrap: break-all;"">
							<p style=""margin-bottom: 10px;"">Lütfen güvenliğiniz için ilk girişte şifrenizi değiştiriniz.</p>
						</div>
						<!--end:Email content-->
						<div style=""padding-bottom: 10px"">T-Central
						<tr>
							<td align=""center"" valign=""center"" style=""font-size: 13px; text-align:center;padding: 20px; color: #6d6e7c;"">
								<p>Copyright &copy;
								<a href=""https://t-central.com.tr"" rel=""noopener"" target=""_blank"">T-Central</a>.</p>
							</td>
						</tr></br></div>
					</div>
				</td>
			</tr>
		</tbody>
	</table>
</div>";

            email = email.Replace("@Icerik", icerik);
            return email;
        }
    }
}
