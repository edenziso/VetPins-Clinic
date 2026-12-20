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

## Domestic pig skull and mandible

Mammal Research Institute, Polish Academy of Sciences (2022), [Sus domestica 171882, version 1.2](https://doi.org/10.48370/OFD/BZJSSC), [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/). Download the three STL files into one directory. Run `python3 web/build/import_mripas.py DIRECTORY` with NumPy 1.26.4 from the repository root.

The import checks the first 1,680,117 articulated triangles against the isolated skull and verifies a rigid fit of the remaining 654,805 triangles to the jaw within 0.001 scanner units. It retains their assembled pose, clusters vertices on a common grid and converts axes. The source span of 273.353 scanner units becomes 0.27304 scene units after simplification. The provisional conversion assumes millimetres. Physical length is unverified. Do not use the model for measurements.

The [233-target Unity check](../audits/PinTest233.csv) includes two whole-part targets, Cranium and Mandibula. Both first hits landed on their intended mesh in the viewport. No finer pig landmark labels were inferred.

### Other open collections reviewed

- [Bos taurus 146091](https://doi.org/10.48370/OFD/CR4JZV) has separate skull and jaw files. Articulated alignment, dimensions and correspondence to current cattle pins remain unverified.
- [Equus ferus 90484](https://doi.org/10.48370/OFD/PB8ZQI) is catalogued as Tarpan. [Zenodo horse bone](https://zenodo.org/records/10296692) lacks a precise anatomical label and measured dimensions in its description. Neither replaces domestic horse targets.
