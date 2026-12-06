import { TestBed } from '@angular/core/testing';
import { BrowserExport } from '../core/browser-export';
import { API, configure } from '../testing/fake-api';
import { Playlist } from './playlist';

const TEXT = 'Chan Chan - Compay Segundo\nLa cumparsita\n';

async function setup(copy = vi.fn().mockResolvedValue(undefined)) {
  const browser = { copy, download: vi.fn() };
  const http = configure({ provide: BrowserExport, useValue: browser });
  const fixture = TestBed.createComponent(Playlist);
  fixture.componentRef.setInput('stem', 'latam_music');
  TestBed.tick();
  http
    .expectOne(`${API}/regions`)
    .flush([{ stem: 'latam_music', label: 'Latin America', sortOrder: 1, trackCount: 2 }]);
  http.expectOne(`${API}/regions/latam_music/playlist`).flush(TEXT);
  await fixture.whenStable();
  const el = fixture.nativeElement as HTMLElement;
  const press = async (label: string) => {
    [...el.querySelectorAll('button')].find((b) => b.textContent?.includes(label))!.click();
    await fixture.whenStable();
  };
  return { browser, el, press };
}

describe('Playlist', () => {
  it('shows the playlist text and its length', async () => {
    const { el } = await setup();

    expect(el.querySelector('textarea')?.value).toBe(TEXT);
    expect(el.querySelector('.actions')?.textContent).toContain('2 tracks');
  });

  it('copies and downloads the text', async () => {
    const { browser, el, press } = await setup();

    await press('Copy');
    expect(browser.copy).toHaveBeenCalledWith(TEXT);
    expect(el.querySelector('.status')?.textContent).toBe('Copied.');

    await press('Download');
    expect(browser.download).toHaveBeenCalledWith('latam_music-playlist.txt', TEXT);
  });

  it('explains what to do when copying is blocked', async () => {
    const { el, press } = await setup(vi.fn().mockRejectedValue(new Error('denied')));

    await press('Copy');

    expect(el.querySelector('.status')?.textContent).toContain('Copying was blocked');
  });
});
