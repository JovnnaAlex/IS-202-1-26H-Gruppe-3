using Kriseportal.Web.Models.Entities;
using Kriseportal.Web.Services;

namespace Kriseportal.Tests;

// B36: tester reglene for godkjenning av forespørsler i RequestService.
// Servicen bruker ikke databasen, så testene lager objektene direkte i minnet.
public class RequestServiceTests
{
    private readonly RequestService _service = new();

    // Et behov på 2 stk, en ressurs med 3 stk og en forespørsel på 2 stk
    private static (Request request, Need need, Resource resource) LagData(
        int behov = 2, int ressurs = 3, int forespurt = 2)
    {
        var need = new Need { Quantity = behov, Status = NeedStatus.New };
        var resource = new Resource { Quantity = ressurs, Availability = ResourceAvailability.Available };
        var request = new Request { Quantity = forespurt, Status = RequestStatus.Proposed };
        return (request, need, resource);
    }

    [Fact]
    public void Confirm_SetterForesporselenTilBekreftet()
    {
        var (request, need, resource) = LagData();

        _service.Confirm(request, need, resource, 2, confirmedForNeed: 0, confirmedForResource: 0);

        Assert.Equal(RequestStatus.Confirmed, request.Status);
        Assert.NotNull(request.RespondedAt);
    }

    [Fact]
    public void Confirm_FulltDekketBehov_BlirTildelt()
    {
        var (request, need, resource) = LagData(behov: 2, forespurt: 2);

        var fulltDekket = _service.Confirm(request, need, resource, 2, 0, 0);

        Assert.True(fulltDekket);
        Assert.Equal(NeedStatus.Assigned, need.Status);
    }

    [Fact]
    public void Confirm_DelvisDekketBehov_BlirVurderesOgIkkeTildelt()
    {
        var (request, need, resource) = LagData(behov: 5, forespurt: 2);

        var fulltDekket = _service.Confirm(request, need, resource, 2, 0, 0);

        Assert.False(fulltDekket);
        Assert.Equal(NeedStatus.UnderReview, need.Status);
    }

    [Fact]
    public void Confirm_AlleEnheteneFordelt_RessursenBlirReservert()
    {
        var (request, need, resource) = LagData(behov: 3, ressurs: 3, forespurt: 3);

        _service.Confirm(request, need, resource, 3, 0, 0);

        Assert.Equal(ResourceAvailability.Reserved, resource.Availability);
    }

    [Fact]
    public void Confirm_LedigeEnheterIgjen_RessursenErFortsattTilgjengelig()
    {
        var (request, need, resource) = LagData(behov: 2, ressurs: 3, forespurt: 2);

        _service.Confirm(request, need, resource, 2, 0, 0);

        Assert.Equal(ResourceAvailability.Available, resource.Availability);
    }

    [Fact]
    public void MaxConfirmable_KanIkkeOverdekkeBehovet()
    {
        // Behovet trenger 2, og 1 er allerede bekreftet fra en annen ressurs
        var (request, need, resource) = LagData(behov: 2, ressurs: 3, forespurt: 2);

        var maks = _service.MaxConfirmable(request, need, resource, confirmedForNeed: 1, confirmedForResource: 0);

        Assert.Equal(1, maks);
    }

    [Fact]
    public void Confirm_ForMangeEnheter_Avvises()
    {
        var (request, need, resource) = LagData(behov: 2, forespurt: 2);

        Assert.Throws<InvalidOperationException>(() =>
            _service.Confirm(request, need, resource, 3, 0, 0));
    }
}