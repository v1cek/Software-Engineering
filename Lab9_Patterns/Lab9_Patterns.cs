using Patterns;

var hud = new InventoryHud();
var log = new PickupLog();
var events = new EventManager();
events.Subscribe(hud);
events.Subscribe(log);

new CoinPickup(events).Collect();
new RoundBonus().Apply();
Console.WriteLine($"Score read through another caller: {GameManager.Instance.Score}");

events.Unsubscribe(hud);
events.Publish("Potion");
Console.WriteLine("Direct calls require changing the pickup when a recipient is added:");
new DirectPickup(hud, log).Collect();

PatternsPractice.Run();
