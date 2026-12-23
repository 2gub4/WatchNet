import { Directive, ElementRef, afterRenderEffect, inject, input, output } from '@angular/core';

@Directive({
  selector: '[wnInfiniteScroll]',
})
export class InfiniteScroll {
  readonly canLoad = input<boolean>(true);
  readonly marginPx = input<number>(400);
  readonly recheckOn = input<unknown>();

  protected readonly reached = output<void>();
  protected readonly domElement = inject(ElementRef<HTMLElement>);

  private observer: IntersectionObserver | null = null;
  private isIntersecting = false;
  private hasInitializedRecheck = false;
  private lastRecheckToken: unknown = undefined;
  private pendingRecheck = false;

  constructor() {
    afterRenderEffect({
      read: (onCleanup) => {
        if (typeof IntersectionObserver === 'undefined') return;

        const element = this.domElement.nativeElement;
        const observer = new IntersectionObserver(
          (entries) => {
            const intersecting = entries[0]?.isIntersecting ?? false;
            this.isIntersecting = intersecting;
            if (intersecting && this.canLoad()) {
              this.reached.emit();
            }
          },
          { rootMargin: `${this.marginPx()}px 0px` },
        );

        this.observer = observer;
        observer.observe(element);

        onCleanup(() => {
          observer.disconnect();
          if (this.observer === observer) {
            this.observer = null;
          }
        });
      },
    });

    afterRenderEffect({
      read: () => {
        const token = this.recheckOn();
        const canLoadNow = this.canLoad();

        if (!this.hasInitializedRecheck) {
          this.hasInitializedRecheck = true;
          this.lastRecheckToken = token;
          return;
        }

        if (token !== this.lastRecheckToken) {
          this.lastRecheckToken = token;
          this.pendingRecheck = true;
        }

        if (!canLoadNow || !this.observer) return;
        if (!this.pendingRecheck && !this.isIntersecting) return;

        this.pendingRecheck = false;
        const element = this.domElement.nativeElement;
        this.observer.unobserve(element);
        this.observer.observe(element);
      },
    });
  }
}
