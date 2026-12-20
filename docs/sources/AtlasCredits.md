# Comparative MRI and forelimb datasets

## Horse

David André Barrière, Mathilde Valenchon, Ludovic Calandreau, Léa Lansade and Matthieu Keller. [The Turone Equine Brain Templates and Atlases](https://zenodo.org/records/10731031), DOI 10.5281/zenodo.10731031. [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/). The supplied archive matched MD5 1fc60c356f17120fbd5bdf8e21d0f8ea. Selected atlas IDs from atlas_labels.txt were extracted from atlas.nii.gz. Bilateral labels are displayed together. Volumes shown in the study notes are label voxel counts times 0.512 cubic millimetres for this template, rounded to whole units. They are not clinical reference intervals. Only a subset of regions is shown. Adjacent labels that would hide the pin are omitted during quizzes.

## Yucatan minipig

[Virginia Tech Yucatan brain MRI templates](https://lacontelab.github.io/VT-Yucatan-MRI-Template/), [NeuroImage 2021](https://doi.org/10.1016/j.neuroimage.2021.118015). The TNL70 white and grey matter probability maps from release v0.1.0 are distributed with their surface adaptations under [CC BY-NC-SA 3.0 US](https://creativecommons.org/licenses/by-nc-sa/3.0/us/). For noncommercial study only. Each mask is thresholded independently at 0.5. These are template tissue boundaries, not named nerve tracts. No maps were transferred between species.

Both MRI sources use marching cubes at the half-voxel binary transition with no added anatomical features. Voxel coordinates were transformed with the source affine into millimetres, then rescaled and reoriented for Unity. The models can be rotated freely. Numbered views do not assert an anatomical orientation.

1. Licenses/restrictions placed on the data: Data to be used for research and teaching purposes. These data are shared under a CC0 1.0 Universal (CC0 1.0) Public Domain Dedication. Materials may be copied, modified and distributed without permission. The original authors would like to have the data cited as: Johnson, Philippa J., Valentin Janvier, Wen-Ming Luh, Marnie Fitz-Maurice, Teresa Southard, Erica F. Barry. (2019) Equine Stereotactic Population Average Brain Atlas with Neuroanatomic Correlation [datset]. Cornell University Library eCommons Repository. https://doi.org/10.7298/cyrs-7b51

Cornell University https://ecommons.cornell.edu/items/version/232
University of Illinois, Conrad et al. (2014), https://doi.org/10.1371/journal.pone.0107650. Piglet Brain MRI Atlas v1.2, CC0, https://github.com/Nutrition-Health-Neuroscience-DilgerLab/pig-brain-atlas-v1.2

16 horse and 19 four-week-old piglet regional meshes extracted at a mask threshold of 0.5. The Cornell hypothalamus mask includes intermediate values. Pins were checked against the matching source label within 0.87 voxel units on Mac. Veterinary review pending. Educational use only.

## Equine MRI expansion
33 additional regional surfaces from Barrière et al., The Turone Equine Brain Templates and Atlases, https://doi.org/10.5281/zenodo.10731031 (CC BY 4.0). Meshes extracted from the labeled volume with marching cubes, combining paired labels. These represent atlas regions, including very small segmented areas. They do not reconstruct the peripheral nervous system. Geometric checks are separate from veterinary review.
