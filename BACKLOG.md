# BACKLOG — notes internes (français seul, hors doc bilingue)

# Attentes des hôtes (pp-toolkit)

- **Relevés Studio portés dans la lib** : `ResettableControls` (44 contrôles, relevés sur le catalogue de 113 — les 5
  ajouts de 0.1.3 `ModernAvatarGroup`, `ModernCardGallery`, `ModernMetricCard`, `ModernPersona`, `Table` sont sans relevé),
  `SettableProperties`, et les codes ignorés par le rapport de l'hôte. Ce sont des faits sur le catalogue : relevés ici,
  ils ne restent pas périmés quand le catalogue bouge.

# Relevés

- **`FICHE-RELEVES.md` (M1 à M4)** : `ModernAttachments` au-delà de `MaxAttachmentSize`, caméra et épingles de
  `ViewIn3D`. À relever dans Studio, puis reportés ici (catalogue, runtime) : la fiche se vide.

# À venir

## 0.1.5

- **Formules depuis le modèle du moteur** (demande pp-toolkit) plutôt que par le scan Node de l'hôte. Bloqué par les
  formules que la lib réécrit (`Items.Series1…9` des graphiques, `Order` des colonnes de tables) : il faut un mapping des
  offsets vers le texte du YAML.
