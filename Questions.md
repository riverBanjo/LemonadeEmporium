# Questions
LINQ cleanup & transform (4 pts)
Input: var data = new [] { " a", "B", "", " c ", null, "Dd" };
Return upper-cased, trimmed, non-null/empty items, sorted ascending.

> What I think makes the most sense was this code which removes null and whitespace entries first. Even though you didn't explicitly ask for it I used the localized version of ToUpper to transform the letters. Next step is to order ascending. Lastly, I return it as a list.

```
var data = new[] { " a", "B", "", " c ", null, "Dd" };

var uppercaseLetters = data
    .Where(letter => !string.IsNullOrWhiteSpace(letter))
    .Select(letter => letter.Trim().ToUpperInvariant())
    .OrderBy(letter => letter)
    .ToList();
```

SOLID in practice (4 pts)
Pick two SOLID principles used in API design. For each, give (1) a 1-sentence definition and (2) a concrete example from a typical ASP.NET Core backend (e.g., controllers/services, validation, repositories).

> Single Responsibility Principle
> Definition - Classes should focus on single responsibilities and change only in regards to that domain of responsibility.
>
> Example: The domain `Order` should have an `OrderController` and an `OrderService`. Each class should handle orchestrating and service processing accordingly.

> Dependency Inversion Principle
> Definition - Classes dealing in high level logic should depend upon abstract interfaces and not concrete classes.
>
> Example: The controller `OrderController` uses the `IOrderRepository` rather than the concrete `SQLiteOrderRepository` or `InMemoryOrderRepository`.

ASP.NET Core DI + options (3 pts)
Register IEmailSender with scoped SmtpEmailSender and inject it into a minimal-API endpoint. Also show how you’d bind and read SmtpOptions via IOptions<SmtpOptions>.

```
builder.Services.AddScoped<IEmailSender, SmtpEmailSender>();
app.MapPost("/send-email", async (IEmailSender emailSender, IOptions<SmtpOptions> smtpOptions) =>
{
	await emailSender.SendAsync("test@example.com", "Hello!", "This is a test email.");

	return Results.Ok(new
	{
		Host = smtpOptions.Value.Host,
		Port = smtpOptions.Value.Port,
		Message = "Email sent successfully (simulation)."
	});
});
```

```
public class SmtpEmailSender : IEmailSender
{
	private readonly SmtpOptions _options;

	public SmtpEmailSender(IOptions<SmtpOptions> options)
	{
		_options = options.Value;
	}
}
```

Status codes (3 pts)
Give an example each where you’d return 400, 404, 409 in a REST API.

400:
```
POST /api/orders
{
    "price": -1
}

POST /api/orders
{
    "name": "Widget",
    "price": 19.99 //missing closing paranthesis

GET /api/orders/1234?max=-5
```
404
```
POST /notapi/orders
{
    "orderId": 1234
}

GET /api/orders/0

DELETE /api/orders/0
```
409
```
POST /api/users
{
    "email": email.that.exists@the.system.already
}

POST /api/opportunity
{
    "phone": 1231231234,
    "address": "123 Address lane, exists, INSYSTEM",
    "appointmentId": 101010 // business logic determines that we can't book an appointment for an address that has an appointment already scheduled.
}

DELETE /api/opportunity/1
// Opportunity 1 has an active appointment that hasn't been deleted yet.
```

Async & ConfigureAwait (3 pts)
When (if ever) is ConfigureAwait(false) relevant in ASP.NET Core, and why?

> Due to the TaskScheduler you no longer need to use ConfigureAwait(false) on an await. The only case you'd need it is if your code is running in a SynchronizationContext environment.

Git/Azure DevOps flow (3 pts)
Briefly outline a sensible branch & PR policy for a small team using Azure DevOps repos/pipelines (branches, required checks, code review count).

> have a main branch that's protected. Create a working {worktype}/{itemid}-{slug} off of the main branch where {worktype} is either feature or bugfix. Commit any work into working branch often. Create a Pull Request into the main branch and have an Azure Devops pipeline run: A build, Unit Testing, and a deploy to a develop environment. PR can **not** be merged if:
> - the build failed
> - any automated testing failed
> - there is no passing review
> - there is no passing validation (QA|UAT|AC is met)
> 
> Merged code deploys to a beta environemt where a sanity check is performed before swapped to live.