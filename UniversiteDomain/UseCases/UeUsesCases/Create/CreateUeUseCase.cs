using UniversiteDomain.DataAdapters;
using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;
using UniversiteDomain.Exceptions.ParcoursExceptions;
using UniversiteDomain.Exceptions.UeExceptions;

namespace UniversiteDomain.UseCases.UeUsesCases.Create;

public class CreateUeUseCase(IRepositoryFactory repositoryFactory)
{
    public async Task<Ue> ExecuteAsync(string intitule, String numeroUe)
    {
        var ue = new Ue{Intitule = intitule, NumeroUe =  numeroUe};
        return await ExecuteAsync(ue);
    }
    public async Task<Ue> ExecuteAsync(Ue ue)
    {
        await CheckBusinessRules(ue);
        Ue u = await repositoryFactory.UeRepository().CreateAsync(ue);
        repositoryFactory.UeRepository().SaveChangesAsync().Wait();
        return u;
    }
    
    private async Task CheckBusinessRules(Ue ue)
    {
        ArgumentNullException.ThrowIfNull(ue);
        ArgumentNullException.ThrowIfNull(ue.NumeroUe);
        ArgumentNullException.ThrowIfNull(ue.Intitule);
        ArgumentNullException.ThrowIfNull(repositoryFactory);
        
        List<Ue> existe = await repositoryFactory.UeRepository().FindByConditionAsync(u=>u.NumeroUe.Equals(ue.NumeroUe));

        if (existe is {Count:>0}) throw new DuplicateUeException(ue.NumeroUe+ " - ce numéro d'UE existe déjà");
        
        // Le métier définit que les nom doite contenir plus de 3 lettres
        if (ue.Intitule.Length < 3) throw new InvalidIntituleUeException(ue.Intitule +" incorrect - L'intitule d'une ue doit contenir plus de 3 caractères");
    }
}