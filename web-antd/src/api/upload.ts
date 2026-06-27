import http from './request';

/** 上传图片到 Minio，返回 { url, fileName, size } */
export function uploadImageApi(file: File): Promise<{ url: string; fileName: string; size: number }> {
  const form = new FormData();
  form.append('file', file);
  return http.post('/api/upload/image', form, { headers: { 'Content-Type': 'multipart/form-data' } });
}
