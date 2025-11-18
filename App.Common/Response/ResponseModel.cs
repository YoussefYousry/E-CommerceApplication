namespace App.Common.Response
{
    public interface IResponseModel
    {
        int StatusCode { get; set; }
        DateTime Timestamp { get; set; }
        bool IsError { get; set; }  
        string Message { get; set; }
        dynamic Result { get; set; }
        ResponseModel Response(int statusCode, bool isError, string Message, dynamic Data);
    }


    public class ResponseModel : IResponseModel
    {

        public int StatusCode { get; set; }
        public DateTime Timestamp { get; set; }
        public bool IsError { get; set; }
        public string Message { get; set; }
        public dynamic Result { get; set; }


        ResponseModel IResponseModel.Response(int statusCode, bool isError, string Message, dynamic Data)
        {
            return new ResponseModel {
                Timestamp = DateTime.UtcNow, StatusCode = statusCode, IsError= isError, Message = Message, Result = Data };
        }
    }

}
