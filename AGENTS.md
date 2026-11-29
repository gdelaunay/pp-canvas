# Consignes pour les agents

## Documentation en deux langues

- La doc française fait référence : `README.md`, `docs/fr/`. L'anglais en est la traduction : `README.en.md`, `docs/en/`, même arborescence.
- **Toute modification d'une page française se reporte dans sa traduction, dans le même commit** : même fichier, mêmes sections, mêmes tableaux, mêmes liens. Une page ajoutée, déplacée ou supprimée l'est des deux côtés.
- Les ancres changent avec la langue (`#réactivité` → `#reactivity`) : un lien vers une section anglaise vise le titre anglais.
- Restent en français seulement : les fiches de relevé. Les citations relevées sur le player (« Aucun élément à afficher », messages de Studio et de Dataverse) restent en français dans la doc anglaise : c'est ce que l'app affiche.

## Commits

Une ligne en français, préfixée par le type (`feat : …`, `docs : …`, `fix : …`). Dépôt mono-brique : pas de suffixe de brique.

## Messages

Messages de la lib en français (texte de référence, clé) et en anglais (`en.json`) : un texte ajouté ou changé passe par `T($"…")`, puis le test de traduction et sa traduction dans `en.json`. La CI vérifie que tout est traduit.

## Frontière hôte / lib

La lib compile sans `FrameworkReference Microsoft.AspNetCore.App`, sans `Azure.Identity` et sans accès disque hors des ports. Tout ce qui exige réseau, port ou disque reste chez les hôtes (pp-runtimes, pp-toolkit) : voir `pp-canvas.md`.
