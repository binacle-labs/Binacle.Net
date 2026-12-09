# frozen_string_literal: true

module Binacle
  module Docs
    module Versions
      # The pages that send a reader to the current version.
      class Redirects
        LAYOUT = 'redirect'

        def initialize(site, current)
          @site = site
          @current = current
        end

        def stamp
          pages = (@site.pages + @site.documents).select { |doc| doc.data['layout'].to_s == LAYOUT }
          return if pages.empty?

          url = current_root
          pages.each { |doc| point(doc, url) }
        end

        private

        # The redirect page's canonical is the page it points at, which is what says the two are one
        # destination. Both keys carry the same url so the head and the redirect cannot disagree.
        def point(doc, url)
          doc.data['redirect_to'] ||= url
          doc.data['canonical'] ||= doc.data['redirect_to']
          doc.data['robots'] ||= 'noindex'
        end

        def current_root
          folder = "#{VersionGenerator::COLLECTION}/#{@current}"
          index = %r{\A#{Regexp.escape(folder)}/index\.\w+\z}
          found = @site.documents.find { |doc| doc.relative_path.to_s.match?(index) }
          raise Error, "#{folder}/index has no document, so a redirect has nowhere to point" if found.nil?

          found.url
        end
      end
    end
  end
end
