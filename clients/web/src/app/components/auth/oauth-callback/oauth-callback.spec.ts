import { ComponentFixture, TestBed } from '@angular/core/testing';
import { OauthCallback } from './oauth-callback';

describe('OauthCallback', () => {
  let postedMessages: unknown[];
  let channelClosed: boolean;
  let closeSpy: ReturnType<typeof vi.spyOn>;
  const originalBroadcastChannel = globalThis.BroadcastChannel;

  beforeEach(async () => {
    postedMessages = [];
    channelClosed = false;

    class MockBroadcastChannel {
      constructor(public readonly name: string) {}
      postMessage(msg: unknown): void {
        postedMessages.push(msg);
      }
      close(): void {
        channelClosed = true;
      }
    }

    globalThis.BroadcastChannel = MockBroadcastChannel as unknown as typeof BroadcastChannel;
    closeSpy = vi.spyOn(window, 'close').mockImplementation(() => undefined);

    await TestBed.configureTestingModule({
      imports: [OauthCallback],
    }).compileComponents();
  });

  afterEach(() => {
    globalThis.BroadcastChannel = originalBroadcastChannel;
    closeSpy.mockRestore();
    window.location.hash = '';
  });

  it('should broadcast token payload from URL hash and close the popup window', async () => {
    window.location.hash =
      '#token=jwt-abc&tokenExpiration=2026-12-26T20%3A00%3A00.0000000Z&firstSignIn=true';

    const fixture: ComponentFixture<OauthCallback> = TestBed.createComponent(OauthCallback);
    await fixture.whenStable();

    expect(postedMessages).toEqual([
      {
        token: 'jwt-abc',
        tokenExpiration: '2026-12-26T20:00:00.0000000Z',
        firstSignIn: true,
      },
    ]);
    expect(channelClosed).toBe(true);
    expect(closeSpy).toHaveBeenCalledTimes(1);
  });

  it('should broadcast error code when hash contains an error parameter', async () => {
    window.location.hash = '#error=account-locked';

    const fixture: ComponentFixture<OauthCallback> = TestBed.createComponent(OauthCallback);
    await fixture.whenStable();

    expect(postedMessages).toEqual([{ error: 'account-locked' }]);
    expect(channelClosed).toBe(true);
    expect(closeSpy).toHaveBeenCalledTimes(1);
  });
});
