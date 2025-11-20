using System;
using System.IO;
using System.Text;
using Coloring_App.Scripts.StateMachine.Enums;
using Event;
using IndieStudio.DrawingAndColoring.Logic;
using Newtonsoft.Json;
using UnityEngine;

namespace Drawing.SaveDrawing
{
    [RequireComponent(typeof(SaveLineRendererData))]
    public class SaveFileData : MonoBehaviour
    {
        [SerializeField] private Camera camera;
        [SerializeField] private SaveLineRendererData saveLineRendererData;
        [SerializeField] private Transform pParentPos;
        [SerializeField] private GameManager manager;

        private void OnValidate()
        {
            saveLineRendererData = GetComponent<SaveLineRendererData>();
        }

        private void OnEnable()
        {
            GameData.IsFromGamePlay = true;
        }

        // private void Update()
        // {
        //     if (Input.GetKeyDown(KeyCode.Space))
        //     {
        //         Debug.LogFormat("SaveData");
        //        // SaveDrawingData();
        //     }
        // }

        public void SaveDrawingData(Callback callback)
        {
            if (DrawingData.drawingCharacterData.IsTempData)
            {
                Debug.Log("IsTempData");
                callback?.Invoke();
                return;
            }

            Transform DrawArea = pParentPos.GetChild(0);
            if (DrawArea.childCount <= 0)
            {
                if (File.Exists(GetFileLoc))
                {
                    File.Delete(GetFileLoc);
                }

                if (DrawingData.currentType == CharacterType.ColouringGame)
                {
                    var output = GetCameraOutput.GetCameraOutputByte(camera);
                    string previewImageJson = Convert.ToBase64String(output);
                    string drawingData = "{\"DrawingData\":[]}";
                    UploadImageSend uploadImageSend = new UploadImageSend(DrawingData.drawingCharacterData.Name,
                        DrawingData.currentType.ToString(), previewImageJson, drawingData);
                    SaveImageApi.UploadArtUI(uploadImageSend, (success, response) => UploadCallBack(success, response, callback));                    
                }
                else
                {
                    Debug.Log("Blank Drawing"); 
                    callback?.Invoke();
                }
                
               
                return;
            }

            //PopUpManager.OnShowLoading(true);
            CallSavePicture(callback);
            //DeserializeAndShow(pParentPos.GetChild(0), JsonData);
        }

        private void CallSavePicture(Callback callback)
        {
            var output = GetCameraOutput.GetCameraOutputByte(camera);
            string previewImageJson = Convert.ToBase64String(output);
            string JsonData = saveLineRendererData.GetLineRendererData(pParentPos.GetChild(0));
            string textJsonData = manager.GetTextDataJson();
            DrawingSaveData drawingSaveData = new DrawingSaveData(previewImageJson, JsonData, textJsonData);
            string saveJson = JsonConvert.SerializeObject(drawingSaveData);
            GameData.lastSavedData = saveJson;
            GetCameraOutput.SaveFile(GetFileLoc, saveJson);
            UploadImageSend uploadImageSend = new UploadImageSend(DrawingData.drawingCharacterData.Name,
                DrawingData.currentType.ToString(), previewImageJson, JsonData);
            SaveImageApi.UploadArtUI(uploadImageSend, (success, response) => UploadCallBack(success, response, callback));
            Debug.Log("DrawingType : "+DrawingData.currentType.ToString());
            Debug.LogFormat("SaveJson {0}", saveJson);
        }

        private void UploadCallBack(bool success, ResponseBase response,Callback callback)
        {
            if (success)
            {
                if (response.succeeded)
                {
                    callback?.Invoke();
                }
                else
                {
                    PopUpManager._handlePopUp.DisableSavePopup();
                    string msg = string.Empty;
                    if (GameData.language == Language.English)
                    {
                        msg = "We faced error in saving picture";
                    }
                    else
                    {
                        msg = "사진을 저장하는 중 오류가 발생했습니다.";
                    }
                    PopUpManager.OnWarningPopUp(msg);
                    
                    
                    //Save error popup
                }
            }
            else
            {
                PopUpManager._handlePopUp.DisableSavePopup();
                string msg = string.Empty;
                if (GameData.language == Language.English)
                {
                    msg = "Server not Responding";
                }
                else
                {
                    msg = "서버가 응답하지 않음";
                }
                PopUpManager.OnWarningPopUp(msg);
                CallSavePicture(callback);
                //server not responding popup
            }
        }
        

        public byte[] GetArtOutput()
        {
            var output = GetCameraOutput.GetCameraOutputByte(camera);
            return output;
        }

        public string GetArtBase64()
        {
            byte[] artByte = GetArtOutput();
            string base64 = Convert.ToBase64String(artByte);
            return base64;
        }

        public string GetDrawAreaJsonData()
        {
            Transform DrawArea = pParentPos.GetChild(0);
            string jsonData = saveLineRendererData.GetLineRendererData(DrawArea);

            return jsonData;
        }

        private string GetFileLoc => $"{Application.persistentDataPath}/{DrawingData.drawingCharacterData.Name}.txt";

        public static string ScreenShotName()
        {
            return $"{Application.persistentDataPath}/screen_{System.DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss")}.png";
        }

        public void InstantiateSavedData(Transform transform , string savedJson)
        {
            Debug.Log($"saved json : \n\n{savedJson}");
            if (!string.IsNullOrEmpty(savedJson))
            {
                DeserializeAndShow(transform, savedJson);
            }
        }

        private void DeserializeAndShow(Transform transform, string JsonData)
        {
            saveLineRendererData.DeserializeAndShowData(JsonData, transform);
        }
    }
}