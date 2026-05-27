-- =============================================================================
-- Workin Gestor — Promover usuário a admin
-- =============================================================================
-- Como rodar no Supabase:
--   1) Abra o dashboard do projeto: https://supabase.com/dashboard
--   2) Menu lateral: SQL Editor → New query
--   3) Cole este script, troque o e-mail abaixo e clique em "Run"
--   4) Saia e entre de novo no Gestor — o painel admin aparecerá no menu
-- =============================================================================

-- IMPORTANTE: substitua pelo e-mail do usuário que você já cadastrou via app/API.
-- Se você ainda não tem um usuário, registre um primeiro em:
--   POST http://localhost:8000/api/v1/auth/register
--   { "nome": "Seu Nome", "email": "seu@email.com", "senha": "SenhaForte123", "tipo_usuario": "CLIENTE" }

UPDATE public.usuarios
   SET is_admin = TRUE,
       is_ativo = TRUE,
       is_verificado = TRUE
 WHERE email = 'TROQUE_PELO_SEU_EMAIL@exemplo.com';

-- Verifica se atualizou
SELECT id, nome, email, tipo_usuario, is_admin, is_ativo
  FROM public.usuarios
 WHERE email = 'TROQUE_PELO_SEU_EMAIL@exemplo.com';
