# Схемы базы

Файл строится из кода, вручную его не правят: см. `OBB.Tests/SchemaDocTests.cs`.

Таблиц: 23. PK — ключ строки, FK — ссылка на другую таблицу, «необязательно» — поле может быть пустым.

## Всё вместе

```mermaid
erDiagram
  SubjectKinds ||--o{ Subjects : " "
  Subjects ||--o{ Titles : " "
  Subjects ||--o{ Images : " "
  Subjects ||--o{ Impressions : " "
  Subjects ||--o| People : " "
  LinkKinds ||--o{ LinkRules : " "
  SubjectKinds ||--o{ LinkRules : " "
  LinkRules ||--o{ Links : " "
  Subjects ||--o{ Links : " "
  Links ||--o{ CastRoles : " "
  SubjectKinds ||--o{ Works : " "
  Subjects ||--o| Works : " "
  Subjects |o--o{ Copies : " "
  Works ||--o{ Copies : " "
  Copies ||--o{ CopyParts : " "
  CopyParts ||--o{ PartContents : " "
  Works ||--o{ PartContents : " "
  CopyParts ||--o{ Files : " "
  Disks ||--o{ Files : " "
  Files ||--o{ FileChecks : " "
  CopyParts ||--o| VideoParts : " "
  Languages |o--o{ AudioTracks : " "
  Subjects |o--o{ AudioTracks : " "
  VideoParts ||--o{ AudioTracks : " "
  Languages |o--o{ SubtitleTracks : " "
  VideoParts ||--o{ SubtitleTracks : " "
  Changes ||--o{ ChangeFields : " "
```

## Страницы

Всё, что показывает страница сама о себе: названия, картинки, впечатления владельца.

```mermaid
erDiagram
  SubjectKinds {
    text Key PK
    text NameRu
    text NameEn
    bool IsWork
  }
  Subjects {
    guid Id PK
    text Kind FK
    text Description "необязательно"
    datetime CreatedAt
    datetime DeletedAt "необязательно"
  }
  Titles {
    guid Id PK
    guid SubjectId FK
    number Position
    text Text
    bool IsRussian
    bool IsOriginal
  }
  Images {
    guid Id PK
    guid SubjectId FK
    word Kind
    text RelativePath
    text SourceUrl "необязательно"
    bool IsMain
  }
  Impressions {
    guid Id PK
    guid SubjectId FK
    date WrittenOn "необязательно"
    text Text
  }
  People {
    guid SubjectId PK, FK
    text Kind FK
    number BornDay "необязательно"
    number BornMonth "необязательно"
    number BornYear "необязательно"
    number DiedDay "необязательно"
    number DiedMonth "необязательно"
    number DiedYear "необязательно"
  }
  SubjectKinds ||--o{ Subjects : "Kind"
  Subjects ||--o{ Titles : "SubjectId"
  Subjects ||--o{ Images : "SubjectId"
  Subjects ||--o{ Impressions : "SubjectId"
  Subjects ||--o| People : "SubjectId, Kind"
```

## Связи

Любые две страницы соединяет строка в `Links`. Что с чем можно соединить, говорит `LinkRules`.

```mermaid
erDiagram
  LinkKinds {
    text Key PK
    text NameRu
    text NameEn "необязательно"
    text ReverseNameRu "необязательно"
    text ReverseNameEn "необязательно"
    bool IsCustom
  }
  LinkRules {
    text LinkKind PK, FK
    text FromKind PK, FK
    text ToKind PK, FK
  }
  Links {
    guid Id PK
    guid FromId FK
    text FromKind FK
    guid ToId FK
    text ToKind FK
    text Kind FK
    number Position "необязательно"
    number Strength "необязательно"
    text Note "необязательно"
    number EndedDay "необязательно"
    number EndedMonth "необязательно"
    number EndedYear "необязательно"
    number StartedDay "необязательно"
    number StartedMonth "необязательно"
    number StartedYear "необязательно"
  }
  CastRoles {
    guid Id PK
    guid LinkId FK
    text LinkKind FK
    text CharacterName
  }
  LinkKinds ||--o{ LinkRules : "LinkKind"
  SubjectKinds ||--o{ LinkRules : "FromKind"
  SubjectKinds ||--o{ LinkRules : "ToKind"
  LinkRules ||--o{ Links : "Kind, FromKind, ToKind"
  Subjects ||--o{ Links : "FromId, FromKind"
  Subjects ||--o{ Links : "ToId, ToKind"
  Links ||--o{ CastRoles : "LinkId, LinkKind"
```

## Копии, файлы и диски

Есть только у того, что можно открыть: произведение → копия → часть → файл на диске.

```mermaid
erDiagram
  Works {
    guid SubjectId PK, FK
    text Kind FK
    bool IsWork FK
    text WhyHere "необязательно"
    text WishNote "необязательно"
    number ReleaseDay "необязательно"
    number ReleaseMonth "необязательно"
    number ReleaseYear
  }
  Copies {
    guid Id PK
    guid WorkId FK
    word Class "необязательно"
    text Edition "необязательно"
    guid PublisherId FK "необязательно"
    text SourceText "необязательно"
  }
  CopyParts {
    guid Id PK
    guid CopyId FK
    number Position
    word Layout
    text EntryPath "необязательно"
    number SizeBytes "необязательно"
    text Sha256 "необязательно"
  }
  PartContents {
    guid CopyPartId PK, FK
    guid WorkId PK, FK
    number Position
  }
  Files {
    guid Id PK
    guid CopyPartId FK
    guid DiskId FK
    text RelativePath
  }
  Disks {
    guid Id PK
    text Name
    text VolumeSerial "необязательно"
    number CapacityBytes "необязательно"
    date PurchasedOn "необязательно"
    datetime LastSeenAt "необязательно"
  }
  FileChecks {
    guid Id PK
    guid FileId FK
    datetime CheckedAt
    word Result
    text ActualSha256 "необязательно"
  }
  SubjectKinds ||--o{ Works : "Kind, IsWork"
  Subjects ||--o| Works : "SubjectId, Kind"
  Subjects |o--o{ Copies : "PublisherId"
  Works ||--o{ Copies : "WorkId"
  Copies ||--o{ CopyParts : "CopyId"
  CopyParts ||--o{ PartContents : "CopyPartId"
  Works ||--o{ PartContents : "WorkId"
  CopyParts ||--o{ Files : "CopyPartId"
  Disks ||--o{ Files : "DiskId"
  Files ||--o{ FileChecks : "FileId"
```

## Видео

Технические данные, которые программа читает из файла сама.

```mermaid
erDiagram
  VideoParts {
    guid CopyPartId PK, FK
    number Width
    number Height
    word Codec
    bool HasHdr10
    bool HasHdr10Plus
    bool HasHlg
    word DolbyVision "необязательно"
    number BitrateKbps "необязательно"
    number DurationSeconds
  }
  AudioTracks {
    guid Id PK
    guid VideoPartId FK
    number Position
    text LanguageCode FK "необязательно"
    word Codec
    word ObjectAudio "необязательно"
    text Channels
    word Translation "необязательно"
    guid TranslatorId FK "необязательно"
    number BitrateKbps "необязательно"
    text Title "необязательно"
  }
  SubtitleTracks {
    guid Id PK
    guid VideoPartId FK
    number Position
    text LanguageCode FK "необязательно"
    word Format
    bool IsForced
    bool IsSdh
    text Title "необязательно"
  }
  Languages {
    text Code PK
    text NameRu
    text NameEn
  }
  CopyParts ||--o| VideoParts : "CopyPartId"
  Languages |o--o{ AudioTracks : "LanguageCode"
  Subjects |o--o{ AudioTracks : "TranslatorId"
  VideoParts ||--o{ AudioTracks : "VideoPartId"
  Languages |o--o{ SubtitleTracks : "LanguageCode"
  VideoParts ||--o{ SubtitleTracks : "VideoPartId"
```

## История

Каждая правка владельца: что было и что стало. Пишется сама при сохранении.

```mermaid
erDiagram
  Changes {
    guid Id PK
    guid SubjectId
    guid OtherSubjectId "необязательно"
    datetime ChangedAt
    word Action
    text TableName
    guid RowId
  }
  ChangeFields {
    guid ChangeId PK, FK
    text Name PK
    text OldValue "необязательно"
    text NewValue "необязательно"
  }
  Changes ||--o{ ChangeFields : "ChangeId"
```
