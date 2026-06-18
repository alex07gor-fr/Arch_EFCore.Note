using Xunit;

namespace Arch.EFCore.Tests;

public class NoteCrudTests
{
    [Fact]
    public async Task Create_Should_Create_Note()
    {
        var note = await NoteCrud.Create(
            "Тестовая заметка",
            DateTimeOffset.UtcNow);

        Assert.True(note.Id > 0);
        Assert.Equal("Тестовая заметка", note.Text);
    }

    [Fact]
    public async Task Read_By_Id_Should_Return_Note()
    {
        var created = await NoteCrud.Create(
            "Поиск по Id",
            DateTimeOffset.UtcNow);

        var found = await NoteCrud.Read(created.Id);

        Assert.NotNull(found);
        Assert.Equal(created.Id, found!.Id);
    }

    [Fact]
    public async Task Read_By_Text_Should_Return_Note()
    {
        await NoteCrud.Create(
            "Очень важная заметка",
            DateTimeOffset.UtcNow);

        var notes = await NoteCrud.Read("важная");

        Assert.NotEmpty(notes);
    }

    [Fact]
    public async Task Update_Should_Change_Text()
    {
        var note = await NoteCrud.Create(
            "Старый текст",
            DateTimeOffset.UtcNow);

        await NoteCrud.Update(
            note,
            "Новый текст");

        var updated = await NoteCrud.Read(note.Id);

        Assert.NotNull(updated);
        Assert.Equal("Новый текст", updated!.Text);
    }

    [Fact]
    public async Task Delete_Should_Remove_Note()
    {
        var note = await NoteCrud.Create(
            "Удаляемая заметка",
            DateTimeOffset.UtcNow);

        await NoteCrud.Delete(note);

        var deleted = await NoteCrud.Read(note.Id);

        Assert.Null(deleted);
    }
}