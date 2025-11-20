using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;
using RestAPI;
using UnityEngine;

public class BooksApi : ApiBase
{
    private const string BookBaseUrl = ServiceUrl.RealBaseUrl +"books/";
    private const string BookAddUrl = BookBaseUrl + "add";
    private const string BookGetUrl = BookBaseUrl + "get";
    private const string BookUpdateUrl = BookBaseUrl + "update";
    private const string PDFUrl = ServiceUrl.RealBaseUrl+"book/generate_pdf";

    #region AddBook

    public delegate void BookAddCallback(bool success,  BookAddResponse addResponse);

    public static void BookAdd(BookAddData bookAddData, BookAddCallback addCallback)
    {
        var jsonData = JsonConvert.SerializeObject(bookAddData);
        WebRequest(BookAddUrl,jsonData,(url, success, data) => HandleBookAdd(success,data,addCallback));
    }

    private static void HandleBookAdd(bool aSuccess, object aData,BookAddCallback callback)
    {
        if (aSuccess)
        {
            var responseData = JsonConvert.DeserializeObject<BookAddResponse>(aData.ToString());
            callback?.Invoke(aSuccess,responseData);
            Debug.Log("BookAddHandleResponse \n"+aData.ToString());
        }
        else
        {
            callback?.Invoke(aSuccess,null);
        }
    }

    #endregion

    #region GetBook

    public delegate void BookGetCallback(bool success, BookGetResponse getResponse);

    public static void BookGet(BookGetCallback getCallback)
    {
       WebRequest(BookGetUrl,string.Empty,((url, success, data) => HandleBookGet(success,data,getCallback) ));
    }

    private static void HandleBookGet(bool aSuccess, object aData, BookGetCallback getCallback)
    {
        if (aSuccess)
        {
            var responseData = JsonConvert.DeserializeObject<BookGetResponse>(aData.ToString());
            Debug.Log("BookGetHandleResponse \n"+aData.ToString());
            getCallback?.Invoke(aSuccess,responseData);
        }
        else
        {
            getCallback?.Invoke(aSuccess,null);
        }
    }

    #endregion

    #region UpdateBook

    public delegate void BookUpdateCallback(bool successful,BookUpdateResponse updateResponse);

    public static void BookUpdate(BookUpdateData updateData, BookUpdateCallback updateCallback)
    {
        var jsonData = JsonConvert.SerializeObject(updateData);
        WebRequest(BookUpdateUrl,jsonData,(url, success, data) => HandleBookUpdate(success, data, updateCallback));
    }

    private static void HandleBookUpdate(bool aSucces, object aData, BookUpdateCallback callback)
    {
        if (aSucces)
        {
            var responseData = JsonConvert.DeserializeObject<BookUpdateResponse>(aData.ToString());
            callback?.Invoke(aSucces,responseData);
        }
        else
        {
            callback?.Invoke(aSucces,null);
        }
        
    }

    #endregion

    #region DownloadBookPDF

    public delegate void DownloadPdfCallback(bool isSuccess,DownloadBookPdfResponse _response);

    public static void DownloadPdf(DownloadBookPdfData pdfData, DownloadPdfCallback _pdfCallback)
    {
        var jsonData = JsonConvert.SerializeObject(pdfData);
        Debug.Log("pdfSendData : "+jsonData);
        WebRequest(PDFUrl,jsonData, ((url, success, data) => HandleDownloadPDF(success,data,_pdfCallback)));
    }

    private static void HandleDownloadPDF(bool aSucces, object aData, DownloadPdfCallback _handlecallback)
    {
        Debug.Log("PDF Handle : "+aData.ToString());
        
        if (aSucces)
        {
            var responseData = JsonConvert.DeserializeObject<DownloadBookPdfResponse>(aData.ToString());
            _handlecallback?.Invoke(aSucces,responseData);
        }
        else
        {
            _handlecallback?.Invoke(aSucces,null);
        }
    }

    #endregion
}

public class DownloadBookPdfData
{
    public string book_id;

    public DownloadBookPdfData(string _bookId)
    {
        book_id = _bookId;
    }
}

public class DownloadBookPdfResponse : ResponseBase
{
    public string PDFgenerate;
}
