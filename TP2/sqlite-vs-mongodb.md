# SQLite (EF Core) vs MongoDB : changements observés

Dans notre TP : le catalogue (`Movie`, `Genre`) est dans **SQLite** via EF Core, et les avis (`Review`) sont dans **MongoDB**.

## Tableau comparatif

| Aspect | SQLite + EF Core | MongoDB |
|---|---|---|
| **Schéma** | Fixe : tables `Movies`, `Genres`, colonnes typées, définies par le modèle | Flexible : collection `reviews` de documents BSON, aucune structure imposée |
| **Migrations** | `dotnet ef migrations add` puis `database update` (dossier `Migrations`, table `__EFMigrationsHistory`) | Aucune. La base et la collection sont créées à la première insertion |
| **Relations** | Clé étrangère `GenreId`, `Include` (jointure) | Pas de jointure : `MovieId` est une simple valeur, sans contrainte |
| **Transactions** | ACID complètes (`SaveChanges` = une transaction, rollback automatique) | Atomicité sur **un seul document**. Transactions multi-documents possibles seulement avec un replica set |
| **Identifiant** | `int` auto-incrémenté | `ObjectId` généré par MongoDB (`string` en C#) |
| **Requêtes** | LINQ traduit en SQL | `Find` / filtres du driver, pipeline d'agrégation |
| **Stockage** | Un fichier local (`CinemaDb.db`), pas de serveur | Un serveur (notre conteneur Docker, port 27017) |
| **Outils** | CLI EF Core, DB Browser for SQLite | `mongosh`, MongoDB Compass |

## Exemples tirés de notre projet

### 1. Schéma : ajouter un champ

Ajouter `Likes` aux avis.

- **SQLite** : modifier la classe, puis créer et appliquer une migration.

```powershell
dotnet ef migrations add AddLikes
dotnet ef database update
```

- **MongoDB** : modifier uniquement la classe, sans migration.

```csharp
public class Review
{
    // ...
    public int Likes { get; set; }   // nouveau champ
}
```

Les anciens documents n'ont pas ce champ, et la valeur par défaut (`0`) est utilisée à la lecture.

### 2. Structure variable

Deux avis de la même collection peuvent avoir des champs différents :

```json
{ "MovieId": 1, "Rating": 5, "Comment": "Super" }
{ "MovieId": 1, "Rating": 4, "Comment": "Bien", "Tags": ["action", "suspense"] }
```

Avec SQL, il faudrait une colonne ou une table supplémentaire pour `Tags`.

### 3. Relations : pas d'intégrité

Supprimer un film dans SQLite **ne supprime pas** ses avis dans MongoDB. Le lien `MovieId` n'est vérifié par personne, donc notre code doit gérer les avis orphelins. C'est aussi pourquoi, dans la vue, on fait deux requêtes séparées (SQLite pour les films, MongoDB pour les avis) au lieu d'une jointure.

### 4. Transactions : deux bases, deux mondes

Il n'existe pas de transaction commune entre SQLite et MongoDB. Si on ajoute un film puis son avis et que la deuxième opération échoue, la première n'est pas annulée.

## Conclusion

- **SQLite / SQL** : adapté aux données structurées, liées et cohérentes (catalogue, locations). Le schéma est strict et évolue par migrations.
- **MongoDB** : adapté aux données à structure variable, surtout lues (avis). Le schéma évolue dans le code, sans migration.
- **Prix à payer avec MongoDB** : pas de jointure, pas d'intégrité référentielle, transactions limitées. C'est notre code qui assure la cohérence entre les deux bases.
