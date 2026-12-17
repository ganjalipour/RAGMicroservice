using VatanAI.Integration.WhatsApp.Models;
using VatanAI.Shared.Grpc.Core;
using VatanAI.Shared.Grpc.Integrations.Booking;

namespace VatanAI.Integration.WhatsApp.Services;

/// <summary>
/// Service for building WhatsApp interactive messages (buttons and lists)
/// </summary>
public interface IInteractiveMessageService
{
    /// <summary>
    /// Build the main menu with primary actions
    /// </summary>
    Task<InteractiveMessage> BuildMainMenuAsync(int businessId, string? businessName = null, CancellationToken ct = default);

    /// <summary>
    /// Build a list of available services
    /// </summary>
    Task<InteractiveMessage> BuildServicesListAsync(int businessId, CancellationToken ct = default);

    /// <summary>
    /// Build a booking menu
    /// </summary>
    Task<InteractiveMessage> BuildBookingMenuAsync(int businessId, CancellationToken ct = default);

    /// <summary>
    /// Build available time slots for a service on a date
    /// </summary>
    Task<InteractiveMessage> BuildTimeSlotsAsync(int businessId, int serviceId, DateTime date, CancellationToken ct = default);

    /// <summary>
    /// Build a booking confirmation prompt
    /// </summary>
    Task<InteractiveMessage> BuildBookingConfirmationAsync(
        int businessId,
        int serviceId,
        DateTime dateTime,
        string customerPhone,
        string customerName,
        CancellationToken ct = default);

    /// <summary>
    /// Build help/FAQ menu
    /// </summary>
    Task<InteractiveMessage> BuildHelpMenuAsync(int businessId, CancellationToken ct = default);

    /// <summary>
    /// Build an appointment details message with actions
    /// </summary>
    Task<InteractiveMessage> BuildAppointmentActionsAsync(int appointmentId, CancellationToken ct = default);
}

public class InteractiveMessageService : IInteractiveMessageService
{
    private readonly BookableServiceGrpc.BookableServiceGrpcClient _serviceClient;
    private readonly TimeSlotService.TimeSlotServiceClient _timeSlotClient;
    private readonly ILogger<InteractiveMessageService> _logger;

    // WhatsApp limits
    private const int MaxButtonCount = 3;
    private const int MaxListSections = 10;
    private const int MaxRowsPerSection = 10;
    private const int MaxTitleLength = 24;
    private const int MaxDescriptionLength = 72;

    public InteractiveMessageService(
        BookableServiceGrpc.BookableServiceGrpcClient serviceClient,
        TimeSlotService.TimeSlotServiceClient timeSlotClient,
        ILogger<InteractiveMessageService> logger)
    {
        _serviceClient = serviceClient;
        _timeSlotClient = timeSlotClient;
        _logger = logger;
    }

    public Task<InteractiveMessage> BuildMainMenuAsync(
        int businessId,
        string? businessName = null,
        CancellationToken ct = default)
    {
        var greeting = string.IsNullOrEmpty(businessName)
            ? "Welcome! How can I help you today?"
            : $"Welcome to {businessName}! How can I help you today?";

        var menu = new InteractiveMessage
        {
            Type = "button",
            Body = new InteractiveBody { Text = greeting },
            Action = new InteractiveAction
            {
                Buttons =
                [
                    CreateButton("menu:services", "Our Services"),
                    CreateButton("menu:book", "Book Now"),
                    CreateButton("menu:help", "Help & FAQ")
                ]
            }
        };

        return Task.FromResult(menu);
    }

    public async Task<InteractiveMessage> BuildServicesListAsync(
        int businessId,
        CancellationToken ct = default)
    {
        try
        {
            var response = await _serviceClient.GetServicesAsync(
                new GetServicesRequest
                {
                    BusinessId = businessId,
                    ActiveOnly = true
                },
                cancellationToken: ct);

            if (response.Services.Count == 0)
            {
                return CreateSimpleMessage("No services are currently available.");
            }

            // Group services into sections if needed, or use single section
            var rows = response.Services
                .Take(MaxRowsPerSection)
                .Select(s => new InteractiveSectionRow
                {
                    Id = $"service:{s.Id}",
                    Title = Truncate(s.Name, MaxTitleLength),
                    Description = FormatServiceDescription(s)
                })
                .ToList();

            return new InteractiveMessage
            {
                Type = "list",
                Header = new InteractiveHeader { Text = "Our Services" },
                Body = new InteractiveBody { Text = "Choose a service to book an appointment:" },
                Footer = new InteractiveFooter { Text = "Tap to select" },
                Action = new InteractiveAction
                {
                    Button = "View Services",
                    Sections =
                    [
                        new InteractiveSection
                        {
                            Title = "Available Services",
                            Rows = rows
                        }
                    ]
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch services for business {BusinessId}", businessId);
            return CreateSimpleMessage("Sorry, I couldn't load the services. Please try again.");
        }
    }

    public async Task<InteractiveMessage> BuildBookingMenuAsync(
        int businessId,
        CancellationToken ct = default)
    {
        // For booking menu, we show services as quick selection
        return await BuildServicesListAsync(businessId, ct);
    }

    public async Task<InteractiveMessage> BuildTimeSlotsAsync(
        int businessId,
        int serviceId,
        DateTime date,
        CancellationToken ct = default)
    {
        try
        {
            // Get service details first
            var service = await _serviceClient.GetServiceAsync(
                new GetServiceRequest
                {
                    Id = serviceId,
                    BusinessId = businessId
                },
                cancellationToken: ct);

            // Get available slots
            var slotsResponse = await _timeSlotClient.GetAvailableSlotsAsync(
                new GetAvailableSlotsRequest
                {
                    BusinessId = businessId,
                    ServiceId = serviceId,
                    Date = date.ToString("yyyy-MM-dd"),
                    Timezone = "UTC" // TODO: Get customer's timezone
                },
                cancellationToken: ct);

            if (slotsResponse.Slots.Count == 0)
            {
                // No slots available - offer to check another day
                return new InteractiveMessage
                {
                    Type = "button",
                    Body = new InteractiveBody
                    {
                        Text = $"No available times for {service.Name} on {date:dddd, MMMM d}. Would you like to check another day?"
                    },
                    Action = new InteractiveAction
                    {
                        Buttons =
                        [
                            CreateButton($"slot:check:{serviceId}:{date.AddDays(1):yyyy-MM-dd}", "Tomorrow"),
                            CreateButton($"slot:check:{serviceId}:{date.AddDays(7):yyyy-MM-dd}", "Next Week"),
                            CreateButton("menu:main", "Back to Menu")
                        ]
                    }
                };
            }

            // Build time slot list - group by time of day
            var sections = new List<InteractiveSection>();

            var morningSlots = slotsResponse.Slots.Where(s =>
                TimeOnly.Parse(s.LocalStartTime).Hour < 12).ToList();
            var afternoonSlots = slotsResponse.Slots.Where(s =>
                TimeOnly.Parse(s.LocalStartTime).Hour >= 12 && TimeOnly.Parse(s.LocalStartTime).Hour < 17).ToList();
            var eveningSlots = slotsResponse.Slots.Where(s =>
                TimeOnly.Parse(s.LocalStartTime).Hour >= 17).ToList();

            if (morningSlots.Count > 0)
            {
                sections.Add(new InteractiveSection
                {
                    Title = "Morning",
                    Rows = morningSlots.Take(MaxRowsPerSection).Select(s => CreateSlotRow(serviceId, s)).ToList()
                });
            }

            if (afternoonSlots.Count > 0)
            {
                sections.Add(new InteractiveSection
                {
                    Title = "Afternoon",
                    Rows = afternoonSlots.Take(MaxRowsPerSection).Select(s => CreateSlotRow(serviceId, s)).ToList()
                });
            }

            if (eveningSlots.Count > 0)
            {
                sections.Add(new InteractiveSection
                {
                    Title = "Evening",
                    Rows = eveningSlots.Take(MaxRowsPerSection).Select(s => CreateSlotRow(serviceId, s)).ToList()
                });
            }

            // Ensure we don't exceed limits
            sections = sections.Take(MaxListSections).ToList();

            return new InteractiveMessage
            {
                Type = "list",
                Header = new InteractiveHeader { Text = service.Name },
                Body = new InteractiveBody
                {
                    Text = $"Available times on {date:dddd, MMMM d}.\nDuration: {service.DurationMinutes} min"
                },
                Footer = new InteractiveFooter { Text = "Select a time" },
                Action = new InteractiveAction
                {
                    Button = "Select Time",
                    Sections = sections
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch time slots for service {ServiceId}", serviceId);
            return CreateSimpleMessage("Sorry, I couldn't load available times. Please try again.");
        }
    }

    public async Task<InteractiveMessage> BuildBookingConfirmationAsync(
        int businessId,
        int serviceId,
        DateTime dateTime,
        string customerPhone,
        string customerName,
        CancellationToken ct = default)
    {
        try
        {
            var service = await _serviceClient.GetServiceAsync(
                new GetServiceRequest
                {
                    Id = serviceId,
                    BusinessId = businessId
                },
                cancellationToken: ct);

            var priceText = !string.IsNullOrEmpty(service.Price) && service.Price != "0"
                ? $"\nPrice: {service.Currency} {service.Price}"
                : string.Empty;

            return new InteractiveMessage
            {
                Type = "button",
                Header = new InteractiveHeader { Text = "Confirm Booking" },
                Body = new InteractiveBody
                {
                    Text = $"*{service.Name}*\n" +
                           $"Date: {dateTime:dddd, MMMM d, yyyy}\n" +
                           $"Time: {dateTime:h:mm tt}\n" +
                           $"Duration: {service.DurationMinutes} min{priceText}\n\n" +
                           $"Name: {customerName}"
                },
                Action = new InteractiveAction
                {
                    Buttons =
                    [
                        CreateButton($"confirm:{serviceId}:{dateTime:O}", "Confirm"),
                        CreateButton($"cancel:booking", "Cancel")
                    ]
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to build booking confirmation");
            return CreateSimpleMessage("Sorry, there was an error. Please try again.");
        }
    }

    public Task<InteractiveMessage> BuildHelpMenuAsync(
        int businessId,
        CancellationToken ct = default)
    {
        var menu = new InteractiveMessage
        {
            Type = "list",
            Header = new InteractiveHeader { Text = "Help & FAQ" },
            Body = new InteractiveBody { Text = "How can we assist you?" },
            Action = new InteractiveAction
            {
                Button = "Get Help",
                Sections =
                [
                    new InteractiveSection
                    {
                        Title = "Common Questions",
                        Rows =
                        [
                            new InteractiveSectionRow
                            {
                                Id = "faq:hours",
                                Title = "Business Hours",
                                Description = "When are you open?"
                            },
                            new InteractiveSectionRow
                            {
                                Id = "faq:location",
                                Title = "Location",
                                Description = "Where are you located?"
                            },
                            new InteractiveSectionRow
                            {
                                Id = "faq:cancel",
                                Title = "Cancel Appointment",
                                Description = "How to cancel or reschedule"
                            },
                            new InteractiveSectionRow
                            {
                                Id = "faq:payment",
                                Title = "Payment Options",
                                Description = "Accepted payment methods"
                            }
                        ]
                    },
                    new InteractiveSection
                    {
                        Title = "Need More Help?",
                        Rows =
                        [
                            new InteractiveSectionRow
                            {
                                Id = "human:request",
                                Title = "Talk to a Human",
                                Description = "Connect with our team"
                            },
                            new InteractiveSectionRow
                            {
                                Id = "menu:main",
                                Title = "Main Menu",
                                Description = "Go back to start"
                            }
                        ]
                    }
                ]
            }
        };

        return Task.FromResult(menu);
    }

    public Task<InteractiveMessage> BuildAppointmentActionsAsync(
        int appointmentId,
        CancellationToken ct = default)
    {
        var menu = new InteractiveMessage
        {
            Type = "button",
            Body = new InteractiveBody { Text = "What would you like to do with this appointment?" },
            Action = new InteractiveAction
            {
                Buttons =
                [
                    CreateButton($"apt:reschedule:{appointmentId}", "Reschedule"),
                    CreateButton($"apt:cancel:{appointmentId}", "Cancel"),
                    CreateButton("menu:main", "Back")
                ]
            }
        };

        return Task.FromResult(menu);
    }

    #region Helpers

    private static InteractiveButton CreateButton(string id, string title)
    {
        return new InteractiveButton
        {
            Type = "reply",
            Reply = new InteractiveButtonReply
            {
                Id = id,
                Title = Truncate(title, 20) // WhatsApp button limit
            }
        };
    }

    private static InteractiveSectionRow CreateSlotRow(int serviceId, AvailableSlot slot)
    {
        var staffInfo = !string.IsNullOrEmpty(slot.UserName) ? $" with {slot.UserName}" : string.Empty;

        return new InteractiveSectionRow
        {
            Id = $"slot:{serviceId}:{slot.StartTime}",
            Title = $"{slot.LocalStartTime} - {slot.LocalEndTime}",
            Description = slot.RemainingCapacity > 1
                ? $"{slot.RemainingCapacity} spots{staffInfo}"
                : $"1 spot{staffInfo}"
        };
    }

    private static string FormatServiceDescription(BookableServiceDto service)
    {
        var parts = new List<string>();

        parts.Add($"{service.DurationMinutes} min");

        if (!string.IsNullOrEmpty(service.Price) && service.Price != "0")
        {
            var currency = !string.IsNullOrEmpty(service.Currency) ? service.Currency : "$";
            parts.Add($"{currency}{service.Price}");
        }

        var description = string.Join(" | ", parts);
        return Truncate(description, MaxDescriptionLength);
    }

    private static string Truncate(string text, int maxLength)
    {
        if (string.IsNullOrEmpty(text)) return string.Empty;
        return text.Length <= maxLength ? text : text[..(maxLength - 3)] + "...";
    }

    private static InteractiveMessage CreateSimpleMessage(string text)
    {
        return new InteractiveMessage
        {
            Type = "button",
            Body = new InteractiveBody { Text = text },
            Action = new InteractiveAction
            {
                Buttons =
                [
                    CreateButton("menu:main", "Main Menu")
                ]
            }
        };
    }

    #endregion
}
