using Kriseportal.Web.Models.Entities;

namespace Kriseportal.Web.Services;

// B35: Felles regler for å godkjenne en forespørsel.
// Brukes både fra varsel-popupen (RequestsController) og fra leverandørportalen
// (ResourceProviderController), så begge veiene gjør nøyaktig det samme.
//
// Servicen snakker ikke med databasen. Controlleren henter dataene og lagrer dem,
// mens servicen bestemmer hva som skal skje. Derfor kan reglene testes uten database.
public interface IRequestService
{
    int MaxConfirmable(Request request, Need need, Resource resource,
        int confirmedForNeed, int confirmedForResource);

    bool Confirm(Request request, Need need, Resource resource, int quantity,
        int confirmedForNeed, int confirmedForResource);
}

public class RequestService : IRequestService
{
    // Hvor mange enheter som kan godkjennes. Aldri mer enn det som er forespurt,
    // det behovet fortsatt mangler, eller det ressursen har igjen.
    public int MaxConfirmable(Request request, Need need, Resource resource,
        int confirmedForNeed, int confirmedForResource)
    {
        var behovetMangler = need.Quantity - confirmedForNeed;
        var ressursenHarIgjen = resource.Quantity - confirmedForResource;

        return Math.Max(0, Math.Min(request.Quantity,
            Math.Min(behovetMangler, ressursenHarIgjen)));
    }

    // Godkjenner forespørselen og oppdaterer statusene.
    // Svarer true når behovet er fullt dekket etter godkjenningen.
    public bool Confirm(Request request, Need need, Resource resource, int quantity,
        int confirmedForNeed, int confirmedForResource)
    {
        // Sikkerhetsnett: controlleren skal ha sjekket dette før den kaller Confirm
        var maks = MaxConfirmable(request, need, resource, confirmedForNeed, confirmedForResource);
        if (quantity < 1 || quantity > maks)
        {
            throw new InvalidOperationException(
                $"Kan bare godkjenne mellom 1 og {maks} {resource.Unit}.");
        }

        request.Quantity = quantity;
        request.Status = RequestStatus.Confirmed;
        request.RespondedAt = DateTime.UtcNow;

        // Når alle enhetene i ressursen er fordelt, er ressursen reservert
        if (confirmedForResource + quantity >= resource.Quantity)
        {
            resource.Availability = ResourceAvailability.Reserved;
        }

        // Behovet går gjennom Vurderes før det blir Tildelt (samme flyt som NeedStatusFlow)
        var fullyCovered = confirmedForNeed + quantity >= need.Quantity;

        if (need.Status == NeedStatus.New)
        {
            need.Status = NeedStatus.UnderReview;
        }

        if (fullyCovered && need.Status == NeedStatus.UnderReview)
        {
            need.Status = NeedStatus.Assigned;
        }

        return fullyCovered;
    }
}