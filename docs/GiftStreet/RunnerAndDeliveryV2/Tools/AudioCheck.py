"""Check real mixer samples against the native clip; no subjective listening claim."""
from pathlib import Path
import numpy as np,json,csv
d=Path('docs/GiftStreet/RunnerAndDeliveryV2');native=json.loads((d/'FINAL_NATIVE_CONTRACT.json').read_text())['knock']
assert native['readable'],'Native clip export is required; do not infer an audio pass'
source=np.fromfile('Temp/FullUpdate/OriginalKnock.f32',dtype='<f4').reshape(-1,native['channels']).mean(axis=1).astype(float)
output=[]
for name in ['GiftStreet_1x','GiftStreet_2x','LanternLane_1x','LanternLane_2x']:
 rate=2 if name.endswith('2x')else 1
 rows=list(csv.DictReader((d/'Videos'/f'{name}.csv').open()));pcm=np.memmap(f'Temp/FullUpdate/{name}.f32',dtype='<f4',mode='r').reshape(-1,2)
 template=np.interp(np.arange(round(len(source)/native['frequency']/rate*48000))*rate*native['frequency']/48000,np.arange(len(source)),source)
 for house in range(1,11):
  visit=[r for r in rows if r['house']==str(house) and r['phase']=='delivery']
  r=min(visit,key=lambda r:abs(float(r['visitSeconds'])-.62));expected=float(r['seconds'])-(float(r['visitSeconds'])-.62)/rate
  start=max(0,int((expected-.15)*48000));end=min(len(pcm),int((expected+len(template)/48000+.15)*48000));window=np.array(pcm[start:end],dtype=float).mean(axis=1)
  n=1<<(len(window)+len(template)-1).bit_length();corr=np.fft.irfft(np.fft.rfft(window,n)*np.fft.rfft(template[::-1],n),n)[len(template)-1:len(window)]
  energy=np.r_[0,np.cumsum(window*window)];den=np.sqrt(np.maximum(1e-20,(energy[len(template):]-energy[:-len(template)])*np.dot(template,template)));score=corr/den;i=int(np.argmax(score));actual=(start+i)/48000
  for k,onset in enumerate(native['contacts']):
   attack=actual+onset/rate;centre=int(attack*48000);half=max(1,round(.02/rate*48000));part=np.array(pcm[max(0,centre-half):centre+half],dtype=float);near=min(visit,key=lambda r:abs(float(r['visitSeconds'])-(.62+onset)))
   output.append(dict(video=name,house=house,knock=k+1,rate=rate,clip_correlation=float(score[i]),predicted_clip_start=expected,matched_clip_start=actual,start_error_ms=1000*(actual-expected),attack_seconds=attack,local_contact_seconds=.62+onset,peak=float(np.abs(part).max()),rms=float(np.sqrt(np.mean(part*part))),nearest_native_frame=near['output'],nearest_native_visit=near['visitSeconds'],knuckle_gap_mm=1000*float(near['knuckleGap'])))
with(d/'AUDIO_CONTACTS.csv').open('w',newline='')as f:
 w=csv.DictWriter(f,fieldnames=output[0]);w.writeheader();w.writerows(output)
summary=dict(rows=len(output),expected_onset_rows_present=len(output)==120,independent_attack_detection=False,minimum_clip_correlation=min(r['clip_correlation']for r in output),maximum_start_error_ms=max(abs(r['start_error_ms'])for r in output),max_sampled_knuckle_gap_mm=max(r['knuckle_gap_mm']for r in output),sampled_audio_peak=max(r['peak']for r in output),subjective_listening='unverified: review tool rejected audio input; no listening pass is invented',method='The complete native AudioClip.GetData export is correlated against captured Unity AudioRenderer PCM at the real production 1x/2x pitches. Three known source onset offsets are then applied to that matched clip start, not independently detected as separate peaks. This measures signal/timing presence with correlation; it does not replace subjective listening or infer exact between-frame fist geometry.')
(d/'AUDIO_VERIFICATION.json').write_text(json.dumps(summary,indent=2)+'\n');print(json.dumps(summary,indent=2))
