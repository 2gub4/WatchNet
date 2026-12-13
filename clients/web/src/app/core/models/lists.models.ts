import { ListType } from './enums.models';
import { MediaItemDto } from './media.models';

export interface UserListSummaryDto {
  readonly id: number;
  readonly name: string;
  readonly type: ListType;
  readonly color: string;
  readonly description: string | null;
  readonly creationTime: string;
  readonly isPublic: boolean;
  readonly itemCount: number;
}

export interface UserListDetailsDto {
  readonly id: number;
  readonly name: string;
  readonly type: ListType;
  readonly color: string;
  readonly description: string | null;
  readonly creationTime: string;
  readonly isPublic: boolean;
  readonly items: readonly MediaItemDto[];
}

export interface CreateUserListDto {
  readonly name: string;
  readonly description?: string | null;
  readonly color?: string | null;
  readonly isPublic?: boolean;
}

export interface UpdateUserListDto {
  readonly name?: string | null;
  readonly description?: string | null;
  readonly color?: string | null;
  readonly isPublic?: boolean | null;
}

export interface ListItemDto {
  readonly userListId: number;
  readonly mediaItemId: number;
}
