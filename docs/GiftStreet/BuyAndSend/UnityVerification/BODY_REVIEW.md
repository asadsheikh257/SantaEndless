# Why Santa raises his elbow at the door

**The delivery pose is driving the problem.** After knocking, Santa keeps his upper arm almost horizontal while his glove drops toward the ground. His right elbow sits just **2.2 cm below his shoulder**. The pose recurs at all 20 doors. Both arms flare again after he hands over the present. The same mesh can take a much more relaxed pose without a re-rig.

[The Ivanovs in the game camera](Body/lantern-lane-10-06.jpg) matches the reported picture. The [normal-speed teddy visit](Videos/NaturalBuySend.mp4) shows the motion around 15 and 20 seconds. The following comparison uses a temporary inspection camera, the same model and the same door at 2.35 seconds on its visit clock.

| Current delivery | Elbow guidance removed | Free-hand lock released |
|---|---|---|
| ![Right elbow flared high](Body/Saved-235.jpg) | ![Lower elbow but the palm still droops](Body/NoHint-235.jpg) | ![Upper arm by torso with the wrist relaxed](Body/NoFreeLock-235.jpg) |
| 85.45° from vertical down, elbow 2.20 cm below shoulder | 36.46°, 22.34 cm below | 14.92°, 26.84 cm below |

The middle and right pictures are **temporary diagnostic tests**. No change to the saved animation, actors, rigs, clips, streets or cameras was made. The last pose demonstrates the cause. Using it throughout the visit could put the hand through the parcel or miss the door.

## What the code does

[GiftStage.cs](../../../../Assets/SantaGiftStreet/Runtime/GiftStage.cs#L280-L301) reduces the right hand's knock influence and later releases both hands from the parcel. In [GiftActor.Set](../../../../Assets/SantaGiftStreet/Runtime/GiftActor.cs#L102-L159), the fallback blends to a fixed resting palm while keeping hand position and rotation at full strength. The elbow hint also stays at its full configured weight. Santa's hint points 0.60 units to the side, 0.25 down and 0.15 forward from the upper arm. His right rest target is fixed near the waist. Satisfying both targets pushes his elbow out. Removing just the elbow hint leaves the glove bent down.

At 8.50 seconds after the handoff, the same three tests measured 83.80°, 41.48° and 10.19° for the right upper arm. [Current](Body/Saved-850.jpg) · [Without elbow hint](Body/NoHint-850.jpg) · [Without the resting hand lock](Body/NoFreeLock-850.jpg) · [All 27 measurements](Body/ArmControl.json)

## Both sides of the exchange

| Approaching the gift | Santa lets go | Recipient takes the weight |
|---|---|---|
| ![Ivanovs receiver reaches](Body/lantern-lane-10-11.jpg) | ![Hands and gift during release](Body/lantern-lane-10-12.jpg) | ![Box appears unsupported as elbows move outward](Body/lantern-lane-10-14.jpg) |

- **Santa** looks most convincing while actively supporting the parcel. His glove turns sharply as he releases it. Around 6.84 s the median angle between forearm and hand direction is 105.67°. At 8.49 s, his right and left upper arms are respectively 83.74° and 79.94° from down. The right sleeve obscures part of the exchange. The arm pose explains the unusual shoulder silhouette.
- **All eight recipients** enter with very straight elbows. They bend more naturally to accept the parcel, reaching a median of 59.74° around 6.39 s. Afterward several straighten again while the hands turn up sharply. At 8.49 s elbow bend ranges from 0° to 42.37° and the hand direction changes by 76.97° to 92.72° from the forearm. The parcel can appear to float above their palms. The image alone cannot establish the exact gap in 3D.
- **Body and clothing** look stiffest during the change of weight. The recipients keep very upright torsos, with little follow-through in their knees, fingers or expressions. Their dark feet show toe shapes that read as bare feet against the winter clothes, especially at [the Morenos](Body/gift-street-10-11.jpg) and [the Ivanovs](Body/lantern-lane-10-12.jpg). The sleeves and trouser legs exaggerate the silhouette. I found no reason here to rebuild Santa's mesh. The floor contact and hidden surfaces need their own close views before diagnosing clipping or floating.

| Recipient | Example in the game camera | Right elbow bend at 8.49 s, range across visits |
|---|---|---|
| Neighbour 1 | [Gift Street 1](Body/gift-street-01-15.jpg) | 0.0° to 7.8° |
| Neighbour 2 | [Gift Street 2](Body/gift-street-02-15.jpg) | 13.6° to 32.6° |
| Neighbour 3 | [Gift Street 3](Body/gift-street-03-15.jpg) | 2.8° to 12.8° |
| Neighbour 4 | [Gift Street 4](Body/gift-street-04-15.jpg) | 18.8° to 19.3° |
| Neighbour 5 | [Gift Street 5](Body/gift-street-05-15.jpg) | 0.0° to 15.2° |
| Neighbour 6 | [Gift Street 6](Body/gift-street-06-15.jpg) | 0.6° to 20.8° |
| Neighbour 7 | [Gift Street 7](Body/gift-street-07-15.jpg) | 0.0° to 13.0° |
| Neighbour 8 | [Gift Street 8](Body/gift-street-08-15.jpg) | 16.9° to 22.7° |

## Character Selection

[Santa](Roster/0.png), [Sofia](Roster/1.png), [Maria](Roster/2.png), [Brad](Roster/3.png), [Ross](Roster/4.png), [Mark](Roster/5.png), [Karen](Roster/6.png) and [Peter](Roster/7.png) each showed a distinct Avatar playing `Santa_Happy_Idle`. Their arms sit naturally at their sides in the sampled previews. The other runners have more stylized proportions and slimmer limbs. I saw no matching elbow flare there. Karen and Peter were previewable with the store unavailable. These were [idle preview checks](Traces/Roster.json), with no unlocks or claims. Running, equipment and every other gameplay clip were outside this body check.

## Smallest improvement to test next

1. Preserve the calibrated palm contacts for knocking, carrying and transferring. As each hand becomes free, blend the elbow hint, hand position and wrist rotation back to the authored motion. Lower and soften the elbow guide close to the torso. Verify coat, parcel and sack clearance during the blend.
2. Bring the received gift slightly closer, let both palms support its underside, soften the elbows and curl the fingers around the edges. Add a small weight shift and a look toward the gift. Check the foot silhouette before changing costumes.
3. Review the contact, withdrawal and wave at normal and double speed for both streets. Use the production camera and a clear side view to check wrists, finger contact, foot planting and intersections. Keep transfer, lighting and reward times unchanged.

## Evidence limits

The two 2× tours sampled Santa and the actual assigned recipient at 20 times per door, **400 paired samples** in all. [Gift Street data](Body/gift-street.json) · [Lantern Lane data](Body/lantern-lane.json) · [Summary by time and recipient](Body/PoseSummary.json) · [Tour 1](Traces/BodyFirst.json) · [Tour 2](Traces/BodySecond.json). Each row retains the intended and observed visit time. The speed control shows the next available speed.

Angles are geometric measurements. Elbow bend compares upper arm and forearm directions, with 0° straight. Hand direction uses wrist to middle-finger base. It is a proxy for the visible bend. The separate three-way test advanced fresh, temporary copies of Lantern Lane door ten in steps of up to 1/60 s using isolated accounting. Only Santa's controls varied. The game-camera tours are the reference for recipients. Some inspection side views are obscured by the doorway. Mesh height relative to the actor pivot does not measure floor penetration.

[Return to the Editor report](REPORT.md)
