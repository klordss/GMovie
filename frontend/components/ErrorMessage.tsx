interface ErrorMessageProps {
  message: string;
  retry?: () => void;
}

export default function ErrorMessage({ message, retry }: ErrorMessageProps) {
  return (
    <div className="flex items-center justify-center py-12">
      <div className="max-w-md w-full bg-red-900/20 border border-red-800 rounded-lg p-6">
        <div className="flex items-start space-x-3">
          <svg
            className="w-6 h-6 text-red-500 flex-shrink-0 mt-0.5"
            fill="none"
            stroke="currentColor"
            viewBox="0 0 24 24"
          >
            <path
              strokeLinecap="round"
              strokeLinejoin="round"
              strokeWidth={2}
              d="M12 8v4m0 4h.01M21 12a9 9 0 11-18 0 9 9 0 0118 0z"
            />
          </svg>
          <div className="flex-1">
            <h3 className="text-red-400 font-semibold mb-1">Error</h3>
            <p className="text-red-200 text-sm">{message}</p>
            {retry && (
              <button
                onClick={retry}
                className="mt-4 text-sm text-white bg-red-600 hover:bg-red-700 px-4 py-2 rounded transition-colors"
              >
                Try Again
              </button>
            )}
          </div>
        </div>
      </div>
    </div>
  );
}


