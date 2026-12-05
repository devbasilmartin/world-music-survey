import { DOCUMENT, Injectable, inject } from '@angular/core';

/** The browser calls behind "copy" and "download", kept apart so tests can replace them. */
@Injectable({ providedIn: 'root' })
export class BrowserExport {
  private readonly document = inject(DOCUMENT);

  copy(text: string): Promise<void> {
    const clipboard = this.document.defaultView?.navigator.clipboard;
    return clipboard ? clipboard.writeText(text) : Promise.reject(new Error('No clipboard'));
  }

  download(fileName: string, text: string): void {
    const url = URL.createObjectURL(new Blob([text], { type: 'text/plain;charset=utf-8' }));
    const link = this.document.createElement('a');
    link.href = url;
    link.download = fileName;
    link.click();
    URL.revokeObjectURL(url);
  }
}
