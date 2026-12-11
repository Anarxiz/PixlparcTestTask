import { useEffect, useState } from 'react';
import { requestCode, verifyCode } from './api.js';
import { translations } from './translations.js';

function getSavedLanguage() {
  try {
    return localStorage.getItem('registration-language') === 'en' ? 'en' : 'ru';
  } catch {
    return 'ru';
  }
}

export default function App() {
  const [language, setLanguage] = useState(getSavedLanguage);
  const [step, setStep] = useState('email');
  const [email, setEmail] = useState('');
  const [code, setCode] = useState('');
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [errorCode, setErrorCode] = useState('');
  const t = translations[language];

  useEffect(() => {
    document.documentElement.lang = language;
    document.title = translations[language].pageTitle;

    try {
      localStorage.setItem('registration-language', language);
    } catch {}
  }, [language]);

  async function handleSubmit(event) {
    event.preventDefault();
    if (isSubmitting) return;

    setErrorCode('');

    const field = event.currentTarget.elements.namedItem(
      step === 'email' ? 'email' : 'code',
    );

    if (!field.validity.valid) {
      setErrorCode(step === 'email'
        ? (field.validity.valueMissing ? 'email_required' : 'invalid_email')
        : 'invalid_code');
      field.focus();
      return;
    }

    setIsSubmitting(true);

    try {
      if (step === 'email') {
        const address = email.trim();
        await requestCode(address);
        setEmail(address);
        setCode('');
        setStep('code');
      } else {
        await verifyCode(email, code);
        setStep('success');
      }
    } catch (error) {
      setErrorCode(error?.code || 'request_failed');
    } finally {
      setIsSubmitting(false);
    }
  }

  function changeEmail() {
    setCode('');
    setErrorCode('');
    setStep('email');
  }

  function startAgain() {
    setEmail('');
    changeEmail();
  }

  return (
    <main className="page">
      <div className="registration">
        <header className="header">
          <div className="brand">
            <span className="brand-icon" aria-hidden="true">@</span>
            <span>{t.registration}</span>
          </div>

          <div className="language-switch" role="group" aria-label={t.language}>
            <button
              type="button"
              aria-label="Русский"
              aria-pressed={language === 'ru'}
              onClick={() => setLanguage('ru')}
            >
              RU
            </button>
            <button
              type="button"
              aria-label="English"
              aria-pressed={language === 'en'}
              onClick={() => setLanguage('en')}
            >
              EN
            </button>
          </div>
        </header>

        <section className="card" aria-labelledby="page-title">
          {step === 'success' ? (
            <div className="success" role="status">
              <span className="success-icon" aria-hidden="true">✓</span>
              <h1 id="page-title">{t.successTitle}</h1>
              <p>{t.successPrefix} <strong>{email}</strong> {t.successSuffix}</p>
              <button type="button" className="primary" onClick={startAgain}>
                {t.startAgain}
              </button>
            </div>
          ) : (
            <>
              <ol className="steps" aria-label={t.steps}>
                <li aria-current={step === 'email' ? 'step' : undefined}>
                  <span aria-hidden="true">1</span> {t.emailStep}
                </li>
                <li aria-current={step === 'code' ? 'step' : undefined}>
                  <span aria-hidden="true">2</span> {t.codeStep}
                </li>
              </ol>

              <h1 id="page-title">
                {step === 'email' ? t.emailTitle : t.codeTitle}
              </h1>
              <p id="form-description">
                {step === 'email'
                  ? t.emailDescription
                  : <>{t.codeDescription} <strong>{email}</strong>.</>}
              </p>

              <form key={step} onSubmit={handleSubmit} aria-busy={isSubmitting} noValidate>
                <fieldset disabled={isSubmitting}>
                  {step === 'email' ? (
                    <>
                      <label htmlFor="email">{t.emailLabel}</label>
                      <input
                        id="email"
                        name="email"
                        type="email"
                        autoComplete="email"
                        autoCapitalize="none"
                        spellCheck={false}
                        maxLength={254}
                        placeholder="you@example.com"
                        value={email}
                        onChange={(event) => setEmail(event.target.value)}
                        aria-invalid={['email_required', 'invalid_email'].includes(errorCode)}
                        aria-describedby={errorCode ? 'form-description form-error' : 'form-description'}
                        required
                        autoFocus
                      />
                    </>
                  ) : (
                    <>
                      <label htmlFor="code">{t.codeLabel}</label>
                      <input
                        id="code"
                        name="code"
                        className="code-input"
                        type="text"
                        inputMode="numeric"
                        autoComplete="one-time-code"
                        pattern="[0-9]{6}"
                        maxLength={6}
                        placeholder="000000"
                        value={code}
                        onChange={(event) => setCode(
                          event.target.value.replace(/\D/g, '').slice(0, 6),
                        )}
                        aria-invalid={['invalid_code', 'invalid_or_expired_code'].includes(errorCode)}
                        aria-describedby={errorCode ? 'code-hint form-error' : 'code-hint'}
                        required
                        autoFocus
                      />
                      <p id="code-hint" className="hint">{t.codeHint}</p>
                    </>
                  )}

                  {errorCode && (
                    <p id="form-error" className="error" role="alert">
                      {t.errors[errorCode] || t.errors.request_failed}
                    </p>
                  )}

                  <button
                    type="submit"
                    className="primary"
                    disabled={isSubmitting || (step === 'code' && code.length !== 6)}
                  >
                    {isSubmitting
                      ? (step === 'email' ? t.sending : t.verifying)
                      : (step === 'email' ? t.continue : t.confirm)}
                  </button>

                  {step === 'code' && (
                    <button type="button" className="secondary" onClick={changeEmail}>
                      {t.changeEmail}
                    </button>
                  )}
                </fieldset>
              </form>
            </>
          )}
        </section>

        <p className="footer">{t.footer}</p>
      </div>
    </main>
  );
}
