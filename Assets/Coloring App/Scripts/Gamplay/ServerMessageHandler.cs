
    using System;

    public class ServerMessageHandler
    {
        public static string GetMessage(int id)
        {
            var msg = string.Empty;
            switch (GameData.language)
            {
                case Language.English:
                    msg = GetMessageEnglish(id);
                    break;
                case Language.Korean:
                    msg=GetMessageKorean(id);
                    break;
                case Language.None:
                    msg = GetMessageEnglish(id);
                    break;
            }
            return msg;
        }
        private static string GetMessageEnglish(int id)
        {
            var msg = string.Empty;
            switch (id)
            {
                case 1:
                    msg= "user Register successfully";
                    break;
                case 2:
                    msg= "Something went wrong";
                    break;
                case 3:
                    msg= "Email Id already exist";
                    break;
                case 4:
                    msg= "User verified";
                    break;
                case 5:
                    msg= "Please enter correct OTP";
                    break;
                case 6:
                    msg= "user login successfully";
                    break;
                
                case 7:
                    msg= "please enter correct credentials";
                    break;
                case 8:
                    msg= "OTP send successfully";
                    break;
                
                case 9:
                    msg= "something went wrong, given Email Id not exist";
                    break;
                
                case 10:
                    msg= "OTP verified";
                    break;
                
                case 11:
                    msg= "Please enter correct OTP";
                    break;
                
                case 12:
                    msg= "Password changed successfully";
                    break;
                
                case 13:
                    msg= "Password not changed";
                    break;
            }

            return msg;
        }
        private static string GetMessageKorean(int id)
        {
            var msg = string.Empty;
            switch (id)
            {
                case 1:
                    msg= "사용자 등록 성공";
                    break;
                case 2:
                    msg= "Something went wrong. User not registered";
                    break;
                case 3:
                    msg= "이메일 ID가 이미 존재합니다.";
                    break;
                case 4:
                    msg= "사용자 확인됨";
                    break;
                case 5:
                    msg= "정확한 OTP를 입력하세요.";
                    break;
                case 6:
                    msg= "로그인 되었습니다";
                    break; 
                
                case 7:
                    msg= "올바른 자격 증명을 입력하십시오";
                    break; 
                
                case 8:
                    msg= "OTP 전송 성공";
                    break; 
                
                case 9:
                    msg= "이메일 ID가 존재하지 않아 문제가 발생했습니다.";
                    break;
                
                case 10:
                    msg= "OTP 인증됨";
                    break;
                
                case 11:
                    msg= "정확한 OTP를 입력하세요.";
                    break;
                
                case 12:
                    msg= "비밀번호가 성공적으로 변경되었습니다";
                    break;
                
                case 13:
                    msg= "비밀번호가 변경되지 않음";
                    break;
            }
            return msg;
        }
    }
