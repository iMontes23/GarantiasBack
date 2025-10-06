namespace Navistar.Model.Response
{
    public class ExecutionResponse
    {
        public bool Success { get; set; }
        public string Message {  get; set; }
        /*public object Data {  get; set; }*/

        public ExecutionResponse()
        {
            Success = false;
            Message = string.Empty;
            /*Data = null;*/
        }
    }
}
