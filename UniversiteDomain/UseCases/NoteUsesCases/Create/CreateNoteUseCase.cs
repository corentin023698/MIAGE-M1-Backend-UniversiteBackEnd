using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;
using UniversiteDomain.Exceptions.NoteExceptions;

namespace UniversiteDomain.UseCases.NoteUsesCases.Create;

public class CreateNoteUseCase(IRepositoryFactory repositoryFactory)
{
    public async Task<Note> ExecuteAsync(long idEtudiant, long idUe, float valeur)
    {
        var etudiant = await repositoryFactory.EtudiantRepository().FindAsync(idEtudiant);
        var ue =  await repositoryFactory.UeRepository().FindAsync(idUe);
        return await ExecuteAsync(etudiant, ue, valeur);
    }
    
    public async Task<Note> ExecuteAsync(Etudiant etudiant, Ue ue, float valeur)
    {
        await CheckBusinessRules(etudiant, ue, valeur);
        Note note = new Note();
        note.Etudiant = etudiant;
        note.Ue = ue;
        note.Valeur = valeur;
        return await repositoryFactory.NoteRepository().CreateAsync(note);
    }

    private async Task CheckBusinessRules(Etudiant etudiant, Ue ue, float valeur)
    {
        ArgumentNullException.ThrowIfNull(etudiant);
        ArgumentNullException.ThrowIfNull(ue);
        ArgumentNullException.ThrowIfNull(repositoryFactory);

        List<Note> noteExistante =
            await repositoryFactory.NoteRepository().FindByConditionAsync(note => note.Ue.Id.Equals(ue.Id) && note.Etudiant.Id.Equals(etudiant.Id));

        if (noteExistante.Count > 0)
        {
            throw new DuplicateNoteUeException("Une note existe déjà pour l'ue "+ue.Id+" et l'etudiant "+etudiant.Id);
        }

        if (etudiant.ParcoursSuivi == null)
        {
            throw new EtudiantNotInParcoursException("L'etudiant " + etudiant.Id + " n'est pas dans un parcours.");
        }

        if (ue.EnseigneeDans == null || ue.EnseigneeDans.Count < 1)
        {
            throw new UeNotInParcoursException("L'ue " + ue.Id+" n'est dans aucun parcours.");
        }

        if (valeur < 0 || valeur > 20)
        {
            throw new InvalidNoteException("La note doit être comprise entre 0 et 20.");
        }
    }
}