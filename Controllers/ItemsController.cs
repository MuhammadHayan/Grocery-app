using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ItemsController : ControllerBase
{
    private readonly ItemsService _itemsService;

    public ItemsController(ItemsService itemsService) => 
        _itemsService = itemsService;

    [HttpGet]
    public async Task<ActionResult<List<Item>>> Get() =>
        await _itemsService.GetAsync();

    [HttpPost]
    public async Task<IActionResult> Post(Item newItem)
    {
        await _itemsService.CreateAsync(newItem);
        return CreatedAtAction(nameof(Get), new { id = newItem.Id }, newItem);
    }
}
