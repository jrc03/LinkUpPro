namespace LinkUpPro.Application.DTOs.Battleship
{
    public class OperationResultDto
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty;

        public bool GameFinished { get; set; }
        public string? WinnerId { get; set; }
    }

    public class OperationResultDto<T> : OperationResultDto
    {
        public T? Data { get; set; }
    }
}