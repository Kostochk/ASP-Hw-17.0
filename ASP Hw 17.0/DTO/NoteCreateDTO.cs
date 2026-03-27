namespace NoteAPI.DTO
{
    public record NoteCreateDTO(string? Title,
        string? Content);
    public record NoteDTO(Guid Id, string? Title,
        string? Content, DateTime CreateAt);
}
