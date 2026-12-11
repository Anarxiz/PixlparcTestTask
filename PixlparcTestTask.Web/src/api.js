const apiUrl = (import.meta.env.VITE_API_URL || 'https://localhost:7195')
  .replace(/\/$/, '');

class ApiError extends Error {
  constructor(code) {
    super(code);
    this.code = code;
  }
}

async function postJson(path, data) {
  let response;

  try {
    response = await fetch(`${apiUrl}${path}`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(data),
    });
  } catch {
    throw new ApiError('network_error');
  }

  if (!response.ok) {
    const body = await response.json().catch(() => null);

    if (typeof body?.code === 'string') {
      throw new ApiError(body.code);
    }

    if (response.status === 429) {
      throw new ApiError('rate_limited');
    }

    if (response.status === 400) {
      throw new ApiError(
        path === '/verify-code' ? 'invalid_or_expired_code' : 'invalid_email',
      );
    }

    throw new ApiError('request_failed');
  }

  // Успешный ответ может быть пустым: JSON здесь не читаем.
}

export function requestCode(email) {
  return postJson('/request-code', { email });
}

export function verifyCode(email, code) {
  return postJson('/verify-code', { email, code });
}
