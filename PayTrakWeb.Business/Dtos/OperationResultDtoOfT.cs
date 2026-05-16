namespace PayTrakWeb.Business.Dtos;

public class OperationResultDto<T> : OperationResultDto
{
    public T? Data { get; set; }
}
