import { Service, inject, signal, computed, effect, untracked } from '@angular/core';
import { HttpClient, HttpContext, HttpErrorResponse } from '@angular/common/http';
import { CurrentUserService } from '@shared/current-user.service';
import { httpResource } from '@angular/common/http';
import { environment } from '@env/environment';
import {
  ListType,
  MediaItemDto,
  MediaType,
  TmdbMediaPreviewDto,
  UserListDetailsDto,
  UserListSummaryDto,
} from '@models';
import { firstValueFrom } from 'rxjs';
import { toast } from 'ngx-sonner';
import { SKIP_ERROR_TOAST } from '@core/http/interceptors/error.interceptor';

@Service()
export class ListsService {

  private readonly http = inject(HttpClient);
  private readonly userService = inject(CurrentUserService);

  protected readonly hasListsAccess = computed<boolean>(() => 
    this.userService.isAuthenticated() && 
    this.userService.emailConfirmed() &&
    this.userService.isConfirmed()
  );

  constructor() {
    effect(() => {
      const allowed = this.hasListsAccess();
      const userId = this.userService.user()?.id ?? null;

      untracked(() => {
        if (!allowed || !userId) {
          this.reset();
          return;
        }

        //uzupełnić
      });
    });
  }

  reset(): void {
    //uzupełnić
  }

  belongsToList(targetListId: number, mediaType: MediaType, tmdbId: number): boolean {
    if (mediaType === MediaType.Person) return false;
    //uzupełnić
    return true;
  }

}