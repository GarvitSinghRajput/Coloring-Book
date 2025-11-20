namespace Drawing.SaveDrawing
{
    public  class UploadImageSend
    {
        public string name;
        public string category;
        public string base64Image;
        public string drawingObj;


        public UploadImageSend(string name, string category, string base64Image, string drawingObj)
        {
            this.name = name;
            this.category = category;
            this.base64Image = base64Image;
            this.drawingObj = drawingObj;
        }
    }
}