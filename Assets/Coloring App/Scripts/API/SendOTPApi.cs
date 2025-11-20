
    using Newtonsoft.Json;
    using RestAPI;
    using UnityEngine;

    public class SendOTPApi : ApiBase
    {
        private static string SendOtpURL = ServiceURL.BaseURL + "user/send_otp";
        public delegate void OtpCallBack(bool isSucces,OtpResponse data);

        public static void SendOtp(string email,OtpCallBack callBack)
        {

            SendOtpData sendOtpData = new SendOtpData(email);
            var jsonData = JsonConvert.SerializeObject(sendOtpData);
            Debug.Log(jsonData);
            WebRequest(SendOtpURL,jsonData, ((url, success, aData) => HandleOtp(success,aData,callBack)));
        
        }

        private static void HandleOtp(bool aSuccess, object data, OtpCallBack callBack)
        {
            Debug.Log(data.ToString());
            if (aSuccess)
            {
                OtpResponse response = JsonConvert.DeserializeObject<OtpResponse>(data.ToString());
                SetAuthToken(response?.sendOtp.token);
                callBack?.Invoke(aSuccess,response);
            }
            else
            {
                callBack?.Invoke(aSuccess,null);
            }
        }
    }
    public class OtpResponse: ResponseBase
    {
        public SendOtp sendOtp { get; set; }
        public int messageCode { get; set; }
    }
    public class SendOtp
    {
        public string token { get; set; }
        public string otp { get; set; }
    }

    public class SendOtpData
    {
        public string email;

        public SendOtpData(string email)
        {
            this.email = email;
        }
    }
