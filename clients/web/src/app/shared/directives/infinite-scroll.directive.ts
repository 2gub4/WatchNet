import { Directive, output, input, inject, ElementRef, afterRenderEffect, untracked } from "@angular/core";

@Directive({
  selector: '[wnInfiniteScroll]',
})
export class InfiniteScroll {
  
  readonly canLoad = input<boolean>(true);
  readonly marginPx = input<number>(400);
  readonly recheckOn = input<unknown>();

  protected reached = output<void>();
  protected domElement = inject(ElementRef<HTMLElement>);

  constructor() {
    afterRenderEffect({
      read: (onCleanup) => {
        if (typeof IntersectionObserver === 'undefined') return;

        const observer = new IntersectionObserver(
          (entries) => {
            if (entries[0]?.isIntersecting && this.canLoad()) {
              this.reached.emit();
            }
          },
          { rootMargin: `${this.marginPx()}px 0px` }
        );

        observer.observe(this.domElement.nativeElement);
        onCleanup(() => observer.disconnect());
      }
    });

    afterRenderEffect({
      read: () => {
        this.recheckOn();
        
        if (!this.canLoad()) return;

        const rect = this.domElement.nativeElement.getBoundingClientRect();

        if (rect.top <= window.innerHeight + this.marginPx()) {
          untracked(() => this.reached.emit());
        }

      }
    });

  }
  
}
