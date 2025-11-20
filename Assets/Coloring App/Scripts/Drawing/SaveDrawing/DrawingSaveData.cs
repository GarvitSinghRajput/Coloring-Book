namespace Drawing.SaveDrawing
{
    public class DrawingSaveData
    {
        public string UpdatedScreenShot;
        public string DrawingJson;
        public string TextJson;

        public DrawingSaveData(string updatedScreenShot, string drawingJson, string textJson)
        {
            UpdatedScreenShot = updatedScreenShot;
            DrawingJson = drawingJson;
            TextJson = textJson;
        }
    }
}