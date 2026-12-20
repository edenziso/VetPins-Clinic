# Bone scale and candidate specimens

## Current build

Skeletal meshes use the source atlas convention of metres. The viewer keeps skeletal transforms at unit scale and changes the orthographic camera framing. Two isolated bones can fill the same panel at different zoom levels. On-screen lengths are not physical measurements. The source atlas normalizes the horse to 1.6 m at the withers. Its bovine reference is a young animal, not a generic adult. See the [atlas build scripts](https://github.com/Ketbome/vet-atlas/tree/424cfcc9a559da87847575bbfb5c0e780847d25f/scripts).

For the [Yucatan minipig data](https://data.mendeley.com/datasets/7s6k7vftrk/1), the release check compared every packed triangle with the 12 archived STLs after the original millimetre-to-metre conversion, depth reflection and winding change. STL itself does not encode units.

The [Unity run](../audits/PinTest231.csv) includes 80 skeletal targets across 44 landmarks, 24 whole bones and 12 vertebrae. The first hit matched the prior triangle for each target. The [coordinate test](../../web/build/check_bones.py) independently reconstructs the 44 fixed pins with a tolerance of 0.001 mm. This tolerance checks numerical consistency only. It does not quantify anatomical accuracy.

## Candidates for review

These are external listings, not assets bundled in the game. Sketchfab lists these as downloadable with attribution. Retain creator, source, license and modifications on import. Confirm scale against specimen measurements and label each target before grading. The official download API requires authentication for the Berlin and Urutaí models.

| Specimen | Provider | Review needed |
| --- | --- | --- |
| [Bovine pelvis](https://sketchfab.com/models/3b9fd01589b34855be90da07e5f95ec1) | FU Berlin Veterinary Anatomy | Match side, measured length and landmarks |
| [Bovine forelimb](https://sketchfab.com/models/12e2bc7b98d04f9e91ccfc89b0bc4937) | FU Berlin Veterinary Anatomy | Plastinate showing muscles, vessels and nerves. Separate target labels not confirmed |
| [Atlas](https://sketchfab.com/models/03790672c886453d907658a06b1d4490), [axis](https://sketchfab.com/models/0e75ccbc664c4236868e3c7d677c90e4), [humerus](https://sketchfab.com/models/157ba51c5ebe4184bf9dd9e16cdeb192), [carpus](https://sketchfab.com/models/0dbee84c8fa942d2b8ab8c13f6bdf2d0), [metacarpus](https://sketchfab.com/models/dcacf74ea3f047dc86756e146c991812), [calcaneus](https://sketchfab.com/models/4679638454724e7e91bae18be05f0769) | ifmaker_urutai, equine | Verify physical dimensions and preserve landmarks during mesh reduction |
| [Domestic pig skull](https://sketchfab.com/3d-models/pig-skull-270c6920fd1247c0b048989e64b96b53) | University of Dundee, DUNUC 2217 | Published length 37 cm. Confirm endpoints and distinguish from wild boar |
