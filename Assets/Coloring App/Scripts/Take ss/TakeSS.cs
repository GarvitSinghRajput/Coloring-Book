using System;
using System.Collections;
using Drawing.SaveDrawing;
using UnityEngine;

public class TakeSS : MonoBehaviour
{
    public void ClickShare(Action _callback)
    {
        StartCoroutine(TakeSSAndShare(_callback));
    }

    private IEnumerator TakeSSAndShare(Action callback)
    {
        var timeStamp = System.DateTime.Now.ToString("dd-MM-yyyy-HH-mm-ss");
        yield return new WaitForEndOfFrame();
        /*var ss = new Texture2D( Screen.width, Screen.height, TextureFormat.RGB24, false );
        ss.ReadPixels( new Rect( 0, 0, Screen.width, Screen.height ), 0, 0 );
        ss.Apply();*/
        NativeGallery.SaveImageToGallery(GetCameraOutput.GetCameraOutputTexture2D(Camera.main), "Tanks", "image");
        //Destroy( ss );
        yield return new WaitForSeconds(3f);
        callback?.Invoke();
    }

}
