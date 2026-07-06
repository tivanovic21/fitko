const userIdCookieName = 'userId';

export function getUserIdCookie(): string | null {
  const cookie = document.cookie
    .split('; ')
    .find((item) => item.startsWith(`${userIdCookieName}=`));

  if (!cookie) {
    return null;
  }

  return decodeURIComponent(cookie.split('=')[1] ?? '');
}

export function setUserIdCookie(userId: string): void {
  const maxAgeSeconds = 60 * 60 * 24 * 30;
  document.cookie = `${userIdCookieName}=${encodeURIComponent(userId)}; Max-Age=${maxAgeSeconds}; Path=/; SameSite=Lax`;
}

export function clearUserIdCookie(): void {
  document.cookie = `${userIdCookieName}=; Max-Age=0; Path=/; SameSite=Lax`;
}
