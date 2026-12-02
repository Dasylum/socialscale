import { api } from './client';
import type { AuthResponse, PagedResult, Post, UserProfile, UserSummary } from '../types';

export async function register(payload: {
  email: string;
  username: string;
  displayName: string;
  password: string;
}): Promise<AuthResponse> {
  const { data } = await api.post<AuthResponse>('/auth/register', payload);
  return data;
}

export async function login(payload: {
  emailOrUsername: string;
  password: string;
}): Promise<AuthResponse> {
  const { data } = await api.post<AuthResponse>('/auth/login', payload);
  return data;
}

export async function getFeed(page = 1): Promise<PagedResult<Post>> {
  const { data } = await api.get<PagedResult<Post>>('/feed', { params: { page, pageSize: 20 } });
  return data;
}

export async function searchUsers(q: string): Promise<UserSummary[]> {
  const { data } = await api.get<UserSummary[]>('/users/search', { params: { q } });
  return data;
}

export async function getProfile(username: string): Promise<UserProfile> {
  const { data } = await api.get<UserProfile>(`/users/${username}`);
  return data;
}

export async function getUserPosts(username: string, page = 1): Promise<PagedResult<Post>> {
  const { data } = await api.get<PagedResult<Post>>(`/users/${username}/posts`, {
    params: { page, pageSize: 12 },
  });
  return data;
}

export async function followUser(userId: string): Promise<void> {
  await api.post(`/users/${userId}/follow`);
}

export async function unfollowUser(userId: string): Promise<void> {
  await api.delete(`/users/${userId}/follow`);
}

export async function createPost(caption: string, image: File): Promise<Post> {
  const form = new FormData();
  form.append('caption', caption);
  form.append('image', image);
  const { data } = await api.post<Post>('/posts', form);
  return data;
}

export async function likePost(postId: string): Promise<void> {
  await api.post(`/posts/${postId}/likes`);
}

export async function unlikePost(postId: string): Promise<void> {
  await api.delete(`/posts/${postId}/likes`);
}
